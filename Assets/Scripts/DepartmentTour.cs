using UnityEngine;
using UnityEngine.InputSystem;

public sealed class DepartmentTour : MonoBehaviour
{
    private static readonly string[] Labels =
    {
        "1 Exterior", "2 Comedor", "3 Cocina", "4 Recámara 1", "5 Recámara 2",
        "6 Baño", "7 Cochera", "8 Azotea", "9 Vajilla"
    };

    [SerializeField] private Camera[] views;
    private int selected;

    public void SetViews(Camera[] cameras) => views = cameras;

    public void SelectView(int index)
    {
        selected = index;
        for (int i = 0; i < views.Length; i++)
            views[i].enabled = i == index;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        for (int i = 0; i < views.Length; i++)
        {
            if (!keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) continue;
            SelectView(i);
            break;
        }
    }

    private void OnGUI()
    {
        const float designWidth = 930;
        const float designHeight = 480;
        float scale = Mathf.Min(Screen.width/designWidth,Screen.height/designHeight);
        var previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        var bar = new Rect((Screen.width/scale-designWidth)*.5f + 12,12,designWidth-24,32);
        int next = GUI.Toolbar(bar,selected,Labels);
        GUI.matrix = previousMatrix;
        if (next != selected) SelectView(next);
    }
}
