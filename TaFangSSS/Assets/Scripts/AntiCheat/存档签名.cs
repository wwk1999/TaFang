using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// 存档完整性：保存时对 JSON 原始字节做 HMAC-SHA256，签名写在文件首行；
/// 读档时先校验原始字节再反序列化，校验失败只记录，不阻断读档。
/// 另外在三个位置留存签名锚点，用于发现“签名被整段删掉”的情况。
/// </summary>
public static class 存档签名
{
    private const string 头标记 = "TFSSS-SIG1:";
    private static readonly byte[] 头标记字节 = Encoding.ASCII.GetBytes(头标记);
    private static readonly byte[] 密钥缓存 = 构建密钥();

    public enum 校验结果
    {
        有效,
        无签名,
        签名不符,
        头部损坏
    }

    /// <summary>
    /// 对 JSON 原始字节计算签名（Base64）。密钥在构建时用碎片异或还原，不保存明文。
    /// </summary>
    public static string 计算(byte[] 数据)
    {
        using (var hmac = new HMACSHA256(密钥缓存))
        {
            return Convert.ToBase64String(hmac.ComputeHash(数据));
        }
    }

    /// <summary>
    /// 把签名写到 JSON 首行：TFSSS-SIG1:xxxx\n{...json...}
    /// 整个文件用一次 File.Replace 原子替换，.bak 自然保留旧签名，不需要额外 .sig 文件。
    /// </summary>
    public static byte[] 封装(byte[] json)
    {
        return 封装(json, 计算(json));
    }

    public static byte[] 封装(byte[] json, string 签名)
    {
        byte[] 头 = Encoding.ASCII.GetBytes(头标记 + 签名 + "\n");
        var 结果 = new byte[头.Length + json.Length];
        Buffer.BlockCopy(头, 0, 结果, 0, 头.Length);
        Buffer.BlockCopy(json, 0, 结果, 头.Length, json.Length);
        return 结果;
    }

    /// <summary>
    /// 拆出签名与 JSON 正文并校验。无签名头时按老存档处理，正文取整个文件。
    /// </summary>
    public static 校验结果 解析(byte[] 文件字节, out byte[] json, out string 签名)
    {
        签名 = null;
        json = 文件字节;
        if (文件字节 == null || 文件字节.Length == 0) return 校验结果.无签名;

        int 换行 = Array.IndexOf(文件字节, (byte)'\n');
        if (换行 <= 0 || 换行 < 头标记字节.Length) return 校验结果.无签名;

        for (int i = 0; i < 头标记字节.Length; i++)
        {
            if (文件字节[i] != 头标记字节[i]) return 校验结果.无签名;
        }

        string 头 = Encoding.ASCII.GetString(文件字节, 0, 换行);
        string 记录签名 = 头.Substring(头标记.Length);
        int 正文长度 = 文件字节.Length - 换行 - 1;
        var 正文 = new byte[正文长度];
        if (正文长度 > 0) Buffer.BlockCopy(文件字节, 换行 + 1, 正文, 0, 正文长度);
        json = 正文;

        if (string.IsNullOrEmpty(记录签名)) return 校验结果.头部损坏;
        string 实际签名 = 计算(正文);
        签名 = 实际签名;
        return string.Equals(实际签名, 记录签名, StringComparison.Ordinal)
            ? 校验结果.有效
            : 校验结果.签名不符;
    }

    /// <summary>
    /// 正文转文本：兼容老存档带 BOM 的情况。
    /// </summary>
    public static string 解码文本(byte[] json)
    {
        if (json == null || json.Length == 0) return string.Empty;
        int 偏移 = 0;
        if (json.Length >= 3 && json[0] == 0xEF && json[1] == 0xBB && json[2] == 0xBF) 偏移 = 3;
        return Encoding.UTF8.GetString(json, 偏移, json.Length - 偏移);
    }

    // ---------------- 锚点：存档目录隐藏文件 + LocalAppData 文件 + PlayerPrefs(注册表) ----------------

    private const string 锚点键 = "__nb_cv";
    private static string 锚点目录 => Path.Combine(Application.persistentDataPath, ".ac");
    private static string 锚点文件1 => Path.Combine(锚点目录, "a0.dat");

    private static string 锚点文件2
    {
        get
        {
            string 根 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(根)) 根 = Application.persistentDataPath;
            return Path.Combine(根, "NebulaCache", "a1.dat");
        }
    }

    private static string 编码锚点()
    {
        byte[] 字节 = Encoding.UTF8.GetBytes(DateTime.UtcNow.Ticks.ToString());
        for (int i = 0; i < 字节.Length; i++)
        {
            字节[i] = (byte)(字节[i] ^ (byte)(0x37 + (i * 11) % 251));
        }
        return Convert.ToBase64String(字节);
    }

    /// <summary>
    /// 记录一份锚点。内容本身不需要参与判定，只用来判断“本机曾经有过签名档”。
    /// </summary>
    public static void 记录锚点(string 签名)
    {
        if (string.IsNullOrEmpty(签名)) return;
        string 值 = 编码锚点();

        try
        {
            Directory.CreateDirectory(锚点目录);
            File.WriteAllText(锚点文件1, 值);
            File.SetAttributes(锚点文件1, FileAttributes.Hidden | FileAttributes.NotContentIndexed);
        }
        catch
        {
            // 锚点写失败不影响存档本身
        }

        try
        {
            string 目录 = Path.GetDirectoryName(锚点文件2);
            if (!string.IsNullOrEmpty(目录)) Directory.CreateDirectory(目录);
            File.WriteAllText(锚点文件2, 值);
            File.SetAttributes(锚点文件2, FileAttributes.Hidden | FileAttributes.NotContentIndexed);
        }
        catch
        {
        }

        try
        {
            PlayerPrefs.SetString(锚点键, 值);
            PlayerPrefs.Save();
        }
        catch
        {
        }
    }

    /// <summary>
    /// 本机是否留有历史签名锚点。用于区分“老存档”和“签名被删掉”。
    /// </summary>
    public static bool 存在锚点()
    {
        try
        {
            if (File.Exists(锚点文件1) && new FileInfo(锚点文件1).Length > 0) return true;
        }
        catch
        {
        }

        try
        {
            if (File.Exists(锚点文件2) && new FileInfo(锚点文件2).Length > 0) return true;
        }
        catch
        {
        }

        try
        {
            if (!string.IsNullOrEmpty(PlayerPrefs.GetString(锚点键, string.Empty))) return true;
        }
        catch
        {
        }

        return false;
    }

    public static void 清除锚点()
    {
        try
        {
            if (File.Exists(锚点文件1)) File.Delete(锚点文件1);
        }
        catch
        {
        }

        try
        {
            if (File.Exists(锚点文件2)) File.Delete(锚点文件2);
        }
        catch
        {
        }

        try
        {
            PlayerPrefs.DeleteKey(锚点键);
            PlayerPrefs.Save();
        }
        catch
        {
        }
    }

    /// <summary>
    /// 给“完全没有签名”的老存档补签；签名不符的保持原样，方便测试检测。
    /// 返回 true 表示文件当前已带有效签名。
    /// </summary>
    public static bool 补签缺失(string 路径)
    {
        try
        {
            if (!File.Exists(路径)) return false;
            byte[] 原始 = File.ReadAllBytes(路径);
            var 状态 = 解析(原始, out var 正文, out _);
            if (状态 == 校验结果.有效) return true;
            if (状态 != 校验结果.无签名) return false;
            清除存档只读属性(路径);
            File.WriteAllBytes(路径, 封装(正文));
            清除存档只读属性(路径);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void 清除存档只读属性(string 路径)
    {
        try
        {
            var 属性 = File.GetAttributes(路径);
            if ((属性 & FileAttributes.ReadOnly) != 0)
            {
                File.SetAttributes(路径, 属性 & ~FileAttributes.ReadOnly);
            }
        }
        catch
        {
        }
    }

    /// <summary>
    /// 构建固定密钥。上线后不要再改，否则所有老存档都会被判定为“签名不符”。
    /// </summary>
    private static byte[] 构建密钥()
    {
        byte[] a =
        {
            0x93, 0x2C, 0x57, 0xE1, 0x0B, 0x6D, 0xF4, 0x38,
            0xA9, 0x15, 0x7E, 0xC2, 0x44, 0x8B, 0xD0, 0x29
        };
        byte[] b =
        {
            0x6F, 0xB8, 0x13, 0xDA, 0x47, 0x91, 0x2E, 0x75,
            0x0C, 0xE6, 0x58, 0x33, 0xBC, 0x82, 0x1D, 0xCA
        };

        var 密钥 = new byte[32];
        for (int i = 0; i < 密钥.Length; i++)
        {
            密钥[i] = (byte)(a[i % a.Length] ^ b[(i * 5 + 3) % b.Length] ^ (0x5A + i * 17));
        }
        return 密钥;
    }
}
