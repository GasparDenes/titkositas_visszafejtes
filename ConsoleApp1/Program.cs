namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        System.Console.Write("Kérek egy mondatot: ");
        string szo = Console.ReadLine();
        int[] titkositott=new int[szo.Length];
        for (int i = 0; i < szo.Length; i++)
        {
            titkositott[i]=Convert.ToChar(szo[i])+3;
            if (i!=szo.Length-1)
            {
                System.Console.Write($"{titkositott[i]} ");
            }
            else
            {
                System.Console.Write($"{titkositott[i]}");
            }
            
        }

        StreamWriter sw = new StreamWriter("titkosiras.txt");
        for (int i = 0; i < titkositott.Length; i++)
        {
            if (i!=titkositott.Length-1)
            {
                sw.Write($"{titkositott[i]} ");
            }
            else
            {
                sw.Write($"{titkositott[i]}");
            }
            
        }
        sw.Close();

        System.Console.Write("Adja meg a fájl nevét(előtte bin fájlban hozza létre): ");
        string user_file=Console.ReadLine();

        StreamReader sr = new StreamReader($"{user_file}.txt");
        string[] encrypted= sr.ReadLine().Split();
        sr.Close();

        char[] decrypted=new char[encrypted.Length];
        StreamWriter sw2= new StreamWriter("nyilt.txt");
        for (int i = 0; i < encrypted.Length; i++)
        {
            int szam=int.Parse(encrypted[i])-3;
            char megfejtett=Convert.ToChar(szam);
            decrypted[i]=megfejtett;
            System.Console.Write($"{decrypted[i]}");
            sw2.Write(decrypted[i]);
        }
        sw2.Close();
    }
}
