namespace vettori_paralleli
{
    internal class Program
    {
        static int randomA()
        {
            Random rand = new Random();
            return rand.Next(100, 1000);
        }

        static void popolaVendite(int[] a, int[] b)
        {
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = randomA();
            }
           
        }
        static void cumulativa(int[] a, int[] b)
        {
            
        }

        static void Main(string[] args)
        {
            int[] a = new int[12];
            int[] b = new int[12];
            popolaVendite(a, b);
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine($"Vendite del mese {i + 1}: {a[i]}");
            }
        }
    }
}
