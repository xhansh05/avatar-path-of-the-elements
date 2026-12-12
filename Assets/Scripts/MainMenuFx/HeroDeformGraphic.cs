using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Кейіпкерді UI ішінде ұсақ тор (mesh) ретінде салады.
/// Әр нүктеге салмақ картасынан (HeroWeights.png) екі сан жазылады:
///   uv1.x — киімнің тербелу күші (плащ, шалбар етегі)
///   uv1.y — тыныс алу күші (кеуде, иық, бас)
/// Таяқ пен қолдарда екеуі де 0, сондықтан таяқ қолдан шықпайды.
/// Қозғалыстың өзі "AvatarMenu/UI Hero Deform" шейдерінде видеокартада есептеледі,
/// сондықтан әр кадрда C# коды ештеңе істемейді (Android үшін тиімді).
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class HeroDeformGraphic : MaskableGraphic
{
    [Header("Текстуралар")]
    [SerializeField] private Texture2D heroTexture;
    [Tooltip("Read/Write қосулы болуы керек. R = киім, G = тыныс, A = кейіпкер аумағы.")]
    [SerializeField] private Texture2D weightsTexture;

    [Header("Тор тығыздығы")]
    [SerializeField, Range(4, 80)] private int columns = 36;
    [SerializeField, Range(4, 80)] private int rows = 36;

    public override Texture mainTexture => heroTexture != null ? heroTexture : s_WhiteTexture;

    protected override void OnEnable()
    {
        base.OnEnable();
        EnsureTexCoord1();
    }

    protected override void OnCanvasHierarchyChanged()
    {
        base.OnCanvasHierarchyChanged();
        EnsureTexCoord1();
    }

    private void EnsureTexCoord1()
    {
        if (canvas != null)
        {
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
        }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();

        bool canRead = weightsTexture != null && weightsTexture.isReadable;
        if (weightsTexture != null && !weightsTexture.isReadable)
        {
            Debug.LogWarning("[HeroDeformGraphic] HeroWeights текстурасында Read/Write қосылмаған — кейіпкер қозғалмайды.", this);
        }

        int cols = Mathf.Max(1, columns);
        int rws = Mathf.Max(1, rows);
        float[] cover = new float[(cols + 1) * (rws + 1)];

        UIVertex vert = UIVertex.simpleVert;
        vert.color = color;

        for (int j = 0; j <= rws; j++)
        {
            for (int i = 0; i <= cols; i++)
            {
                float u = (float)i / cols;
                float v = (float)j / rws;
                Color w = canRead ? weightsTexture.GetPixelBilinear(u, v) : new Color(0f, 0f, 0f, 1f);

                vert.position = new Vector3(r.x + u * r.width, r.y + v * r.height, 0f);
                vert.uv0 = new Vector4(u, v, 0f, 0f);
                vert.uv1 = new Vector4(w.r, w.g, 0f, 0f);
                vh.AddVert(vert);
                cover[j * (cols + 1) + i] = w.a;
            }
        }

        for (int j = 0; j < rws; j++)
        {
            for (int i = 0; i < cols; i++)
            {
                int a = j * (cols + 1) + i;
                int b = a + 1;
                int c = a + cols + 1;
                int d = c + 1;

                // Кейіпкер жоқ бос шаршыларды салмаймыз — артық бояу (overdraw) азаяды
                if (cover[a] + cover[b] + cover[c] + cover[d] < 0.01f) continue;

                vh.AddTriangle(a, c, b);
                vh.AddTriangle(b, c, d);
            }
        }
    }
}
