public class TransactionViewer
{
    public static void DisplayHistory()
    {
        StreamReader reader = null;
        try
        {
            reader = new StreamReader("transactions.txt");
            string content = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("📭 No transaction history yet.");
            }
            else
            {
                Console.WriteLine("\n📜 Transaction History:");
                Console.WriteLine(content);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("📭 No transaction history yet.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"❌ Error reading transaction file: {ex.Message}");
        }
        finally
        {
            reader?.Close();
            Console.WriteLine("📄 Transaction viewer closed.");
        }
    }
}