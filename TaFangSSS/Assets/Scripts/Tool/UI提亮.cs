using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// UI 悬停提亮：UGUI 顶点色是 Color32（上限 1），不能靠 Selectable 的 ColorTint 提亮，
/// 这里给自身及子级的 Image 换成 UIBrightness 材质，悬停时把 _Brightness 乘到 1.3。
/// TMP 文字用的是自己的字体材质，不参与提亮（弹窗里的文案都是美术字图，可以正常变亮）。
/// </summary>
public class UI提亮 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // 预制体里指定，保证 shader 被打包；运行时每个控件实例化一份，互不影响
    public Material 提亮材质;
    public float 悬停亮度 = 1.3f;
    public float 按压亮度 = 1.1f;

    static readonly int 亮度ID = Shader.PropertyToID("_Brightness");

    Material 实例材质;
    bool 已悬停;

    private void Awake()
    {
        if (提亮材质 == null) return;

        实例材质 = new Material(提亮材质) { hideFlags = HideFlags.DontSave };
        设置亮度(1f);

        foreach (Image 图 in GetComponentsInChildren<Image>(true))
        {
            图.material = 实例材质;
        }
    }

    private void OnDisable()
    {
        已悬停 = false;
        设置亮度(1f);
    }

    private void OnDestroy()
    {
        if (实例材质 != null) Destroy(实例材质);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 不可交互的按钮（灰掉）不做提亮
        Selectable 控件 = GetComponent<Selectable>();
        if (控件 != null && !控件.interactable) return;
        已悬停 = true;
        设置亮度(悬停亮度);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        已悬停 = false;
        设置亮度(1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        设置亮度(按压亮度);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        设置亮度(已悬停 ? 悬停亮度 : 1f);
    }

    private void 设置亮度(float 值)
    {
        if (实例材质 != null) 实例材质.SetFloat(亮度ID, 值);
    }
}
