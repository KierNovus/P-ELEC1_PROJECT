using System.Text;

namespace P_ELEC1_PROJECT
{
    // FILE I/O: saves and retrieves receipts from a text file
    public static class ReceiptManager
    {
        public static readonly string DefaultPath =
            Path.Combine(AppContext.BaseDirectory, "receipts.txt");

        // METHOD OVERLOADING: save to the default file or to a chosen path
        public static void Save(Order order)
        {
            Save(order, DefaultPath);
        }

        public static void Save(Order order, string path)
        {
            using (StreamWriter writer = new StreamWriter(path, true, Encoding.UTF8))
            {
                writer.WriteLine("=========== RECEIPT ===========");
                writer.WriteLine(order.GetReceiptText());
                writer.WriteLine("===============================");
                writer.WriteLine();
            }
        }

        public static string Load()
        {
            return Load(DefaultPath);
        }

        public static string Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("No saved receipts found yet.", path);

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
