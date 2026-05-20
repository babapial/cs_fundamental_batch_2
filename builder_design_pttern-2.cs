using System;

//buider design principle


class computer{
    public string gpu;
    public string processor;
    public string powersupply;
    
    public void show_config(){
        Console.WriteLine($"Gpu : {gpu}");
        Console.WriteLine($"Processor : {processor}");
        Console.WriteLine($"Powersupply : {powersupply}");
    }
    
}

class builder_computer : computer{
    private computer c1 = new computer();
    public builder_computer set_gpu(string gpu){
        this.gpu = gpu;
        return this;
    }
    public builder_computer set_processor(string processor){
        this.processor = processor;
        return this;
    }
    public builder_computer set_powersupply(string powersupply){
        this.powersupply = powersupply;
        return this;
    }
}

public class Test
{
	public static void Main()
	{
		computer pc1 = new builder_computer()
		                   .set_gpu("5060 ti")
		                   .set_powersupply("500 watt")
		                   .set_processor("5600g");
		pc1.show_config();
	}
}
