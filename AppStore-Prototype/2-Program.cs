using System;

// ---- The prototype: every device can copy itself ----
public abstract class Device : ICloneable
{
    private string manufacturer = "";
    private double screenSize = 0;
    private int ram = 0;
    private string operatingSystem = "";
    private int capacity = 0;
    private double price = 0;
    private int quantity = 0;

     public string GetManufacturer()
     {
         return manufacturer;
     }
     public void SetManufacturer(string manufacturer)
     {
         this.manufacturer = manufacturer;
     }

     public double GetScreenSize()
     {
         return screenSize;
     }
     public void SetScreenSize(double screenSize)
     {
         this.screenSize = screenSize;
     }

     public int GetRam()
     {
         return ram;
     }
     public void SetRam(int ram)
     {
         this.ram = ram;
     }

     public string GetOperatingSystem()
     {
         return operatingSystem;
     }
     public void SetOperatingSystem(string operatingSystem)
     {
         this.operatingSystem = operatingSystem;
     }

     public int GetCapacity()
     {
         return capacity;
     }
     public void SetCapacity(int capacity)
     {
         this.capacity = capacity;
     }

     public double GetPrice()
     {
         return price;
     }
     public void SetPrice(double price)
     {

        this.price = price;
   }

   public int GetQuantity()
   {
       return quantity;
   }
   public void SetQuantity(int quantity)
   {
       this.quantity = quantity;
   }

   public virtual void DisplayCharacteristics()
   {
       Console.WriteLine("Device: " + this.GetType().Name);
       Console.WriteLine("Manufacturer: " + manufacturer);
       Console.WriteLine("Screen size: " + screenSize + " inch");
       Console.WriteLine("RAM: " + ram + " GB");
       Console.WriteLine("Operating system: " + operatingSystem);
       Console.WriteLine("Capacity: " + capacity + " GB");
       Console.WriteLine("Price: " + price + " EGP");
       Console.WriteLine("Quantity: " + quantity);
   }

   public void ShowTotalPrice()
   {
       Console.WriteLine("Total price: " + (price * quantity) + " EGP");
   }

   public object Clone()
   {
       return this.MemberwiseClone();
   }

   public override string ToString()
   {
       return this.GetType().Name;
   }
}

// ---- Concrete prototypes ----
public class Laptop : Device
{
   private string keyboardType = "";

   public string GetKeyboardType()
   {
       return keyboardType;
   }
   public void SetKeyboardType(string keyboardType)
   {
       this.keyboardType = keyboardType;
   }

   public Laptop()
   {
       SetManufacturer("HP");
       SetScreenSize(15.6);
       SetRam(16);
       SetOperatingSystem("Windows 11");
       SetCapacity(512);
       SetPrice(25000);
       SetQuantity(1);
       SetKeyboardType("QWERTY with backlight");
   }

    public override void DisplayCharacteristics()
   {
       base.DisplayCharacteristics();
       Console.WriteLine("Keyboard type: " + keyboardType);
   }
}

public class Tablet : Device
{
   public Tablet()
   {
       SetManufacturer("Samsung");
       SetScreenSize(11);
       SetRam(8);
       SetOperatingSystem("Android 14");
       SetCapacity(256);
       SetPrice(12000);
       SetQuantity(1);
   }
}

// ---- The registry: keeps one ready object of each type ----
public class Registry
{
   private Device laptopPrototype = new Laptop();
   private Device tabletPrototype = new Tablet();

   public Device GetClone(string deviceType)
   {
       if (deviceType == "Laptop")
       {
            return (Device)laptopPrototype.Clone();
       }
       else if (deviceType == "Tablet")
       {
            return (Device)tabletPrototype.Clone();
       }
       else
       {
            Console.WriteLine("Invalid device type.");
            return null;
       }
   }
}

// ---- The client ----
class Program
{
   static void Main(string[] args)
   {
       Registry reg = new Registry();

       Laptop laptop = (Laptop)reg.GetClone("Laptop");
       Tablet tablet = (Tablet)reg.GetClone("Tablet");

       laptop.SetManufacturer("Lenovo");
       tablet.SetQuantity(2);

       Console.WriteLine("--- Laptop order ---");
       laptop.DisplayCharacteristics();
       laptop.ShowTotalPrice();

       Console.WriteLine();
       Console.WriteLine("--- Tablet order ---");
       tablet.DisplayCharacteristics();
       tablet.ShowTotalPrice();

          Console.WriteLine();
         Device check = reg.GetClone("Laptop");
         Console.WriteLine("Registry laptop is still: " + check.GetManufacturer());
         Console.WriteLine("Same object as the clone? "
                           + object.ReferenceEquals(laptop, check));
    }
}
