namespace SharpPhone1
{
    public class SmartPhone
    {  
        public int Id { get; set; }           
        public string Brand { get; set; }      
        public string Model { get; set; }    
        public int StorageSizeMb { get; set; } 
        public double Price { get; set; }    
        public int Voorraad { get; set; }

       
        public SmartPhone(int id, string brand, string model, int storageSizeMb, double price, int voorraad)
        {
            Id = id;
            Brand = brand;
            Model = model;
            StorageSizeMb = storageSizeMb;
            Price = price;
            Voorraad = voorraad;
        }
        public SmartPhone(int id, string brand, string model, int storageSizeMb, double price)
        {
            Id = id;
            Brand = brand;
            Model = model;
            StorageSizeMb = storageSizeMb;
            Price = price;
        }

        public static SmartPhone CreateSmartPhone(int id, string brand, string model, int storageSizeMb, double price, int voorraad)
        {
            return new SmartPhone(id, brand, model, storageSizeMb, price, voorraad);
        }

    }

}