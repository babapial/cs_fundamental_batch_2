using System;
using System.Xml;

// Target Interface
interface IDataProcessor
{
    void ProcessData();
}

// Old System (Adaptee)
class XMLDataProvider
{
    public string GetXMLData()
    {
        return @"
        <User>
            <Name>Pial</Name>
            <Age>23</Age>
            <Country>Bangladesh</Country>
        </User>";
    }
}

// Adapter
class XmlToJsonAdapter : IDataProcessor
{
    private XMLDataProvider xmlProvider;

    public XmlToJsonAdapter(XMLDataProvider provider)
    {
        xmlProvider = provider;
    }

    public void ProcessData()
    {
        // Get XML Data
        string xmlData = xmlProvider.GetXMLData();

        // Load XML
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xmlData);

        // Extract values
        string name =
            doc.SelectSingleNode("//Name").InnerText;

        string age =
            doc.SelectSingleNode("//Age").InnerText;

        string country =
            doc.SelectSingleNode("//Country").InnerText;

        // Convert to JSON manually
        string json =
        "{\n" +
        $"  \"Name\": \"{name}\",\n" +
        $"  \"Age\": \"{age}\",\n" +
        $"  \"Country\": \"{country}\"\n" +
        "}";

        Console.WriteLine(json);
    }
}

// Client
class Program
{
    static void Main(string[] args)
    {
        XMLDataProvider provider =
            new XMLDataProvider();

        IDataProcessor adapter =
            new XmlToJsonAdapter(provider);

        adapter.ProcessData();
    }
}