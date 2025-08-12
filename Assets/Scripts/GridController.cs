using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class GridController : MonoBehaviour
{
    public UnityAction onSelectionMoved;
    public List<GridElement> elements;
    public List<Texture2D> textures;
    public float angularFrequency = 5;
    public float damping = 0.75f;

    public float nudgeAmount = 0.2f;

    private GridLayoutGroup gridLayoutGroup;
    [SerializeField] private float xSpringPos, ySpringPos, xSpringVel, ySpringVel;
    private Vector2 previousCursorPosition;
    private Vector2 goalCursorPosition;

    private Vector2 selectorPos;

    [SerializeField] private RectTransform selector;


    [SerializeField] private Vector2Int selection = new Vector2Int(0, 0);
    [SerializeField] private Vector2Int previousSelection = new Vector2Int(0, 0);

    private Vector2Int selectionLastFrame = Vector2Int.zero;

    [SerializeField] private Vector2[] cellPositions;


    void Start()
    {
        gridLayoutGroup = GetComponent<GridLayoutGroup>();
        cellPositions = new Vector2[elements.Count];
        StartCoroutine(initGridPositions());
    }

    IEnumerator initGridPositions()
    {
        yield return null;


        RectTransform rect;
        for (int i = 0; i < elements.Count; i++)
        {
            GridElement element = elements[i];
            rect = element.GetComponent<RectTransform>();
            int index = Random.Range(0, textures.Count);
            element.apply(textures[index]);

            cellPositions[i] = new Vector2(rect.anchoredPosition.x, rect.anchoredPosition.y);
        }

        Vector2 zeroPos = GetCellPos(0, 0);
        previousCursorPosition = zeroPos;
        goalCursorPosition = zeroPos;
        selector.anchoredPosition = zeroPos;
    }

    void handleInputs()
    {
        Vector2Int delta = Vector2Int.zero;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            delta.y -= 1;
        }
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            delta.y += 1;
        }
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            delta.x -= 1;
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            delta.x += 1;
        }

        if (delta.x != 0 || delta.y != 0)
        {

            updateCursor(delta);
        }
    }

    void updateCursor(Vector2Int delta)
    {
        //check if would go out of bounds
        Vector2Int proposedIndex = selection + delta;
        bool oobX = proposedIndex.x < 0 || proposedIndex.x > gridLayoutGroup.constraintCount - 1;
        bool oobY = proposedIndex.y < 0 || proposedIndex.y > gridLayoutGroup.constraintCount - 1;

        if (oobX || oobY)
        {
            Debug.Log($"out of range! delta was {delta}");
            //out of range! nudge in direction

            //hack to enable consistent nudging
            Vector2Int reverseDelta = new Vector2Int(oobX ? -delta.x : 0, oobY ? -delta.y : 0);
            previousCursorPosition = GetCellPos(selection + reverseDelta);

            xSpringVel += Mathf.Abs(delta.x) * nudgeAmount;
            ySpringVel += Mathf.Abs(delta.y) * nudgeAmount;
            return;
        }
        xSpringPos = 0;
        ySpringPos = 0;

        previousSelection = selection;
        selection += delta;
        previousCursorPosition = GetCellPos(previousSelection);
        goalCursorPosition = GetCellPos(selection);

        GetCell(previousSelection).selected = false;
        GetCell(selection).selected = true;



    }

    void Update()
    {
        handleInputs();
        selection.x = Mathf.Clamp(selection.x, 0, gridLayoutGroup.constraintCount - 1);
        selection.y = Mathf.Clamp(selection.y, 0, gridLayoutGroup.constraintCount - 1);


        HarmonicSpring.CalcDampedSimpleHarmonicMotion(ref xSpringPos, ref xSpringVel, 1.0f, Time.deltaTime, angularFrequency, damping);
        HarmonicSpring.CalcDampedSimpleHarmonicMotion(ref ySpringPos, ref ySpringVel, 1.0f, Time.deltaTime, angularFrequency, damping);

        selectorPos.x = Mathf.LerpUnclamped(previousCursorPosition.x, goalCursorPosition.x, xSpringPos);
        selectorPos.y = Mathf.LerpUnclamped(previousCursorPosition.y, goalCursorPosition.y, ySpringPos);

        selector.anchoredPosition = selectorPos;




        // if (selection != selectionLastFrame)
        // {
        //     selector.anchoredPosition = GetCellPos(selectionLastFrame.x, selectionLastFrame.y);
        // }
        // selectionLastFrame = selection;
    }

    Vector2 GetCellPos(int x, int y)
    {
        return cellPositions[(y * gridLayoutGroup.constraintCount) + x];
    }

    GridElement GetCell(int x, int y)
    {
        return elements[(y * gridLayoutGroup.constraintCount) + x];
    }

    GridElement GetCell(Vector2Int pos)
    {
        return GetCell(pos.x, pos.y);
    }

    Vector2 GetCellPos(Vector2Int pos)
    {
        return GetCellPos(pos.x, pos.y);
    }
}
