using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class BackgroundPattern : MonoBehaviour
{
    public bool debugResetLines = false;
    public int numLines;
    public Color backgroundColor;
    public Color lineStartColor;
    public Color lineEndColor;
    public float lineStartThickness;
    public float lineEndThickness;
    public Shapes.Rectangle background;
    public Transform lineStart;
    public Transform lineEnd;
    public Transform lineParent;

    public float scrollSpeed = 0.1f;

    public float angle;
    public float lineLength = 10;
    public float lineZOffset = -0.1f;


    [SerializeField] private List<Shapes.Line> lines;
    [SerializeField] private List<float> linePositions;
    [SerializeField] private float lineSpacingNormalized;

    [ExecuteAlways]
    void Update()
    {
        if (debugResetLines)
        {
            debugResetLines = false;
            InitLines();
        }
        lineParent.transform.localPosition = new Vector3(0, 0, lineZOffset);
        for (int i = 0; i < lines.Count; i++)
        {
            linePositions[i] += scrollSpeed * Time.deltaTime;
            if (linePositions[i] > 1.0f)
            {
                linePositions[i] -= 1.0f;
            }

            lines[i].transform.localPosition = Vector3.Lerp(lineStart.localPosition, lineEnd.localPosition, linePositions[i]);
            lines[i].Color = Color.Lerp(lineStartColor, lineEndColor, linePositions[i]);
            lines[i].Thickness = Mathf.Lerp(lineStartThickness, lineEndThickness, linePositions[i]);
        }

        background.Color = backgroundColor;
    }

    [ExecuteAlways]
    void Start()
    {
        InitLines();
    }

    [ExecuteAlways]
    void InitLines()
    {
        Vector3 distanceVector = lineEnd.transform.position - lineStart.transform.position;
        Vector3 distanceDirection = distanceVector.normalized;
        float distance = distanceVector.magnitude;

        lineSpacingNormalized = 1.0f / (numLines);

        float baseAngle = Mathf.Atan2(distanceDirection.y, distanceDirection.x) * Mathf.Rad2Deg;

        if (lines == null)
        {
            lines = new List<Shapes.Line>();
            Debug.Log("lines was null, recreated");
        }

        Shapes.Line[] linesArray = lineParent.GetComponentsInChildren<Shapes.Line>();
        Debug.Log($"found {linesArray.Length} lines, destroying");
        foreach (Shapes.Line line in linesArray)
        {
            DestroyImmediate(line.gameObject);
        }
        lines.Clear();
        linePositions.Clear();

        for (int i = 0; i < numLines; i++)
        {
            Shapes.Line newLine = new GameObject($"Line{i}").AddComponent<Shapes.Line>();
            float t = lineSpacingNormalized * i;
            linePositions.Add(t);

            newLine.transform.parent = lineParent;
            lines.Add(newLine);
            newLine.transform.localPosition = Vector3.Lerp(lineStart.transform.localPosition, lineEnd.transform.localPosition, t);
            newLine.transform.eulerAngles = new Vector3(0, 0, baseAngle + angle);


            newLine.Start = new Vector3(0, lineLength * -0.5f, 0);
            newLine.End = new Vector3(0, lineLength * 0.5f, 0);

            newLine.Thickness = Mathf.Lerp(lineStartThickness, lineEndThickness, t);
            newLine.Color = Color.Lerp(lineStartColor, lineEndColor, t);
        }
    }
}
