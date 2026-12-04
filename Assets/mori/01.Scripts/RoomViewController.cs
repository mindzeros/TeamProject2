using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RoomViewController : MonoBehaviour
{
    [SerializeField] private List<GameObject> rooms = new();
    [field: SerializeField] public GameObject Arrows { get; private set; }
    
    private int currentIndex = 0;
    public bool IsMoveable { get; private set; } = true;
    public GameObject CurrentRoom => rooms.Count > 0 ? rooms[currentIndex] : null;

    private void Start()
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            rooms[i].SetActive(i == currentIndex);
        }
        Arrows.SetActive(IsMoveable && rooms.Count > 1);
    }

    public void SetMoveable(bool isMoveable)
    {
        this.IsMoveable = isMoveable;
        Arrows.SetActive(isMoveable && rooms.Count > 1);
    }

    public void ShowRoom(GameObject room)
    {
        int index = rooms.IndexOf(room);
        if (index >= 0)
            ShowRoom(index);
    }

    public void MoveLeft() => Move(-1);
    public void MoveRight() => Move(1);
    
    private void Move(int direction)
    {
        if (!IsMoveable || rooms.Count < 2) return;

        int nextIndex = (currentIndex + direction + rooms.Count) % rooms.Count;
        ShowRoom(nextIndex);
    }

    private void ShowRoom(int index)
    {
        if (index == currentIndex)
            return;

        rooms[currentIndex].SetActive(false);
        currentIndex = index;
        rooms[currentIndex].SetActive(true);
    }

    private void Update()
    {
        if (!Arrows.activeSelf)
        {
            return;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame && IsMoveable)
        {
            MoveLeft();
        }

        if (Keyboard.current.dKey.wasPressedThisFrame && IsMoveable)
        {
            MoveRight();
        }
    }
}