class DataGeneric<T>
{
    public T data { get; set; }

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + data);
    }
}

class program
{
    static void Main(string[] args)
    {
        DataGeneric<string> dataNim = new DataGeneric<string>("103022400032");

        dataNim.PrintData();
    }
}
