class ListaDupla
{
    private Nodo? Tail { get; set; }
    private Nodo? Head { get; set; }

    public void Add(string Elemento)
    {
        Nodo novo = new();
        novo.SetElemento(Elemento);

        if (Head == null)
        {
            Head = novo;
            Tail = novo;

        }
        else
        {
            novo.SetNext(Head);
            Head.SetPrev(novo); 
            Head = novo;
        }
    }
    public void AddLast(string Elemento)
    {
        Nodo novo = new();
        novo.SetElemento(Elemento);

        if (Tail == null)
        {
            Tail = novo;
            Head = novo;

        }
        else
        {
            novo.SetPrev(Tail);
            Tail.SetNext(novo);
            Tail = novo;
        }


    }
    public void ExibirLista()
    {
        if (Head == null)
        {
            Console.WriteLine("A lista está vazia.");
            return;
        }
        Nodo? atual = Head;
        Console.Write("Lista: ");
        while (atual != null)
        {
            Console.Write(atual.GetElemento() + " <-> ");
            atual = atual.GetNext();
        }
        Console.WriteLine("null");
    }
    
    public void ExibirReverso()
    {
        if(Tail == null)
        {
            Console.WriteLine("A lista está vazia.");
            return;
        }
        Nodo? atual = Tail;
        Console.Write("Lista Reversa: ");
        while (atual != null)
        {
            Console.Write(atual.GetElemento()+ " <-> ");
            atual = atual.GetPrev();
        }
        Console.WriteLine("null");

    }


}