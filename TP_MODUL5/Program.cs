// See https://aka.ms/new-console-template for more information
class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine("Halo user " + user);
    }
}

﻿class DataGeneric<T>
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
        HaloGeneric halo = new HaloGeneric();

        halo.SapaUser<string>("fauzan");

        DataGeneric<string> dataNim = new DataGeneric<string>("103022400032");

        dataNim.PrintData();
    }
}
