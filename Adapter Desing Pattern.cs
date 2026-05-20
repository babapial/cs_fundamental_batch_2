using System;
using System.Xml;

// Target Interface
interface IJsonConverter
{
    string ConvertToJson(string xml);
}

// Adaptee
class XmlService
{
    public XmlDocument LoadXml(string xml)
    {
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xml);

        return doc;
    }
}

// Adapter
class XmlToJsonAdapter : IJsonConverter
{
    private XmlService xmlService;

    public XmlToJsonAdapter(XmlService xmlService)
    {
        this.xmlService = xmlService;
    }

    public string ConvertToJson(string xml)
    {
        XmlDocument doc = xmlService.LoadXml(xml);

        string name = doc.SelectSingleNode("//name").InnerText;
        string age = doc.SelectSingleNode("//age").InnerText;
        string country = doc.SelectSingleNode("//country").InnerText;

        string json =
        "{\n" +
        $"  \"name\": \"{name}\",\n" +
        $"  \"age\": \"{age}\",\n" +
        $"  \"country\": \"{country}\"\n" +
        "}";

        return json;
    }
}

// Client
class Program
{
    static void Main()
    {
        string xmlInput = @"
        <person>
            <name>Pial</name>
            <age>23</age>
            <country>Bangladesh</country>
        </person>";

        XmlService xmlService = new XmlService();

        IJsonConverter adapter =
            new XmlToJsonAdapter(xmlService);

        string json = adapter.ConvertToJson(xmlInput);

        Console.WriteLine(json);
    }
}