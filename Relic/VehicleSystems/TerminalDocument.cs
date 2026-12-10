using UnityEngine;

[CreateAssetMenu(fileName = "TerminalDocument", menuName = "Scriptable Objects/TerminalDocument")]
public class TerminalDocument : ScriptableObject
{
    public string Title;
    public Sprite DocSprite;
    [TextArea(5, 10)] public string Info;
}
