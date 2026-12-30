using System.Collections.Generic;
using UnityEngine;

public class BookShelf : MonoBehaviour
{
    [SerializeField] private List<Book> allBooks = new List<Book>();
    [SerializeField] private List<Book> initialBooksOnShelf = new List<Book>();
    [SerializeField] private Transform[] bookSlots;
    [SerializeField] private PasswordText passwordText;
    [SerializeField] private Transform drawer;
    [SerializeField] private Transform drawerOpenPosition;
    [SerializeField] private float drawerMoveSpeed = 10f;

    private readonly List<Book> row = new List<Book>();
    private readonly List<Book> solution = new List<Book>();
    private bool solved;

    private void Start()
    {
        if (bookSlots == null || bookSlots.Length == 0) return;

        // A thin target across the spines also catches clicks in empty slots.
        var target = gameObject.AddComponent<BoxCollider>();
        target.isTrigger = true;
        Vector3 first = bookSlots[0].localPosition;
        Vector3 last = bookSlots[bookSlots.Length - 1].localPosition;
        target.center = (first + last) / 2 + Vector3.forward * .35f;
        target.size = new Vector3(last.x - first.x + .2f, .52f, .02f);

        foreach (Book book in allBooks)
        {
            if (!book || solution.Contains(book)) continue;
            book.bookShelf = this;
            solution.Add(book);
        }

        foreach (Book book in initialBooksOnShelf)
        {
            if (!book || row.Contains(book) || row.Count >= bookSlots.Length) continue;
            book.Shelve(bookSlots[row.Count], false);
            row.Add(book);
        }

        for (int i = 0; i < solution.Count; i++)
        {
            int other = Random.Range(i, solution.Count);
            (solution[i], solution[other]) = (solution[other], solution[i]);
        }
        if (passwordText) passwordText.UpdatePasswordText(solution);
    }

    private Book selected;
    private int originalIndex;

    public bool BeginSlide(Book book)
    {
        if (selected || book.Moving || !row.Contains(book)) return false;
        selected = book;
        originalIndex = row.IndexOf(book);
        book.Shelve(bookSlots[originalIndex], true, true);
        return true;
    }

    public void Preview(Vector3 aim)
    {
        int from = row.IndexOf(selected);
        int to = NearestSlot(aim, row.Count - 1);
        if (from < 0 || from == to) return;

        row.RemoveAt(from);
        row.Insert(to, selected);
        for (int i = Mathf.Min(from, to); i <= Mathf.Max(from, to); i++)
            row[i].Shelve(bookSlots[i], true, row[i] == selected);
    }

    public void FinishSlide(bool cancel)
    {
        if (!selected) return;
        if (cancel) Preview(bookSlots[originalIndex].position);
        selected.Shelve(bookSlots[row.IndexOf(selected)], true);
        selected = null;
        if (!cancel) CheckSolution();
    }

    private int NearestSlot(Vector3 aim, int last)
    {
        int nearest = 0;
        for (int i = 1; i <= last; i++)
        {
            if (Vector3.Distance(aim, bookSlots[i].position) < Vector3.Distance(aim, bookSlots[nearest].position))
                nearest = i;
        }
        return nearest;
    }

    public void ReturnBook(Book book, InventoryNew inventory, Vector3 aim)
    {
        if (selected || !book || book.bookShelf != this || book.IsOnShelf || book.Moving) return;
        if (inventory.HeldObject != book.gameObject || row.Count >= bookSlots.Length) return;

        // Aim at a spine to insert there, or at the empty space to append.
        int index = NearestSlot(aim, row.Count);

        inventory.RemoveHeldItem(book.gameObject);
        row.Insert(index, book);
        ArrangeFrom(index);
        if (PlayerStateManager.Instance)
            PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);

        CheckSolution();
    }

    private void CheckSolution()
    {
        if (row.Count != solution.Count) return;
        for (int i = 0; i < row.Count; i++)
            if (row[i] != solution[i]) return;
        solved = true;
    }

    private void ArrangeFrom(int index)
    {
        for (int i = index; i < row.Count; i++)
            row[i].Shelve(bookSlots[i], true);
    }

    private void Update()
    {
        if (!solved || !drawer || !drawerOpenPosition) return;
        drawer.position = Vector3.Lerp(drawer.position, drawerOpenPosition.position, Time.deltaTime * drawerMoveSpeed);
        if (Vector3.Distance(drawer.position, drawerOpenPosition.position) < 0.005f)
            drawer.position = drawerOpenPosition.position;
    }
}
