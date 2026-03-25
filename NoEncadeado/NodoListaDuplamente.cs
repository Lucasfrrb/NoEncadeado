class Nodo
{
    private string Elemento;
    private Nodo? Next, Prev;
    

    public Nodo()
    {
        Elemento = "";
        Next = null;
        Prev = null;
    }

    public string GetElemento() { return Elemento; }
    public Nodo? GetNext() { return Next; }
    public Nodo? GetPrev() { return Prev; }
    public void SetElemento (string e) { Elemento = e; }
    public void SetNext (Nodo n) { Next = n; }
    public void SetPrev (Nodo n) { Prev = n; }


}