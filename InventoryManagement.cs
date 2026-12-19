using System;

namespace InventoryManagement
{
    // Ahmed Elsayed - PRODUCT CLASSES

    public abstract class Product
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MinimumStockLevel { get; set; }

        public Product(string id, string name, decimal price,
                       int quantity, int minimumStockLevel)
        {
            ID = id;
            Name = name;
            Price = price;
            Quantity = quantity;
            MinimumStockLevel = minimumStockLevel;
        }

        public void AddQuantity(int amount)
        {
            if (amount > 0)
                Quantity += amount;
        }

        public void RemoveQuantity(int amount)
        {
            if (amount > 0 && amount <= Quantity)
                Quantity -= amount;
        }

        public bool IsLowStock()
        {
            return Quantity <= MinimumStockLevel;
        }

        public abstract string GetProductType();

        public abstract void DisplayInfo();
    }

    public class PerishableProduct : Product
    {
        public DateTime ExpiryDate { get; set; }

        public PerishableProduct(string id, string name, decimal price,
                                 int quantity, int minimumStockLevel,
                                 DateTime expiryDate)
            : base(id, name, price, quantity, minimumStockLevel)
        {
            ExpiryDate = expiryDate;
        }

        public bool IsExpired()
        {
            return ExpiryDate < DateTime.Today;
        }

        public override string GetProductType()
        {
            return "Perishable";
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("ID: " + ID);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine("Quantity: " + Quantity);
            Console.WriteLine("Minimum Stock: " + MinimumStockLevel);
            Console.WriteLine("Expiry Date: " + ExpiryDate.ToShortDateString());
        }
    }

    public class NonPerishableProduct : Product
    {
        public NonPerishableProduct(string id, string name, decimal price,
                                    int quantity, int minimumStockLevel)
            : base(id, name, price, quantity, minimumStockLevel)
        {
        }

        public override string GetProductType()
        {
            return "Non-Perishable";
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("ID: " + ID);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine("Quantity: " + Quantity);
            Console.WriteLine("Minimum Stock: " + MinimumStockLevel);
            Console.WriteLine("Type: Non-Perishable");
        }
    }

    // Mahmoud Eslam - WAREHOUSE

    public class Warehouse
    {
        private Product[] products;
        private int productCount;

        private StockRecord[] stockRecords;
        private int recordCount;

        private StockManager stockManager;

        public Warehouse() : this(10000)
        {
        }

        public Warehouse(int capacity)
        {
            products = new Product[capacity];
            productCount = 0;

            stockRecords = new StockRecord[50000];
            recordCount = 0;

            stockManager = new StockManager();
        }

        public Product[] Products
        {
            get { return products; }
        }

        public int ProductCount
        {
            get { return productCount; }
        }

        public StockRecord[] StockRecords
        {
            get { return stockRecords; }
        }

        public int RecordCount
        {
            get { return recordCount; }
        }

        public void AddProduct(Product product)
        {
            if (product == null)
            {
                Console.WriteLine("Invalid product.");
                return;
            }

            if (productCount == products.Length)
            {
                Console.WriteLine("Warehouse is full.");
                return;
            }

            if (SearchByID(product.ID) != null)
            {
                Console.WriteLine("Product ID already exists.");
                return;
            }

            products[productCount] = product;
            productCount++;

            AddRecord(product, "Added", product.Quantity);

            Console.WriteLine("Product added successfully.");
        }

        public void RemoveProduct(string id)
        {
            int index = -1;

            for (int i = 0; i < productCount; i++)
            {
                if (products[i].ID == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            Product removedProduct = products[index];
            AddRecord(removedProduct, "Removed", removedProduct.Quantity);

            for (int i = index; i < productCount - 1; i++)
            {
                products[i] = products[i + 1];
            }

            products[productCount - 1] = null;
            productCount--;

            Console.WriteLine("Product removed successfully.");
        }

        public Product SearchByID(string id)
        {
            for (int i = 0; i < productCount; i++)
            {
                if (products[i].ID == id)
                    return products[i];
            }

            return null;
        }

        public Product SearchByName(string name)
        {
            for (int i = 0; i < productCount; i++)
            {
                if (products[i].Name.ToLower() == name.ToLower())
                {
                    return products[i];
                }
            }

            return null;
        }

        public void UpdateStock(string id, int amount, string movementType)
        {
            Product p = SearchByID(id);

            if (p == null)
            {
                Console.WriteLine("Product not found.");
            }
            else
            {
                switch (movementType)
                {
                    case "Add":
                        stockManager.IncreaseQuantity(p, amount, stockRecords, ref recordCount);
                        break;

                    case "Remove":
                        stockManager.DecreaseQuantity(p, amount, stockRecords, ref recordCount);
                        break;

                    case "Update":
                        stockManager.UpdateStockQuantity(p, amount, stockRecords, ref recordCount);
                        break;

                    default:
                        Console.WriteLine("Invalid movement type.");
                        break;
                }
            }
        }

        private void AddRecord(Product p, string action, int amount)
        {
            if (recordCount < stockRecords.Length)
            {
                StockRecord record = new StockRecord(p.ID, p.Name, action, amount);

                stockRecords[recordCount] = record;
                recordCount++;
            }
        }

        public void LowStockAlert()
        {
            Console.WriteLine("LOW STOCK PRODUCTS ");

            int count = 0;

            for (int i = 0; i < productCount; i++)
            {
                if (products[i].Quantity <= products[i].MinimumStockLevel)
                {
                    Console.WriteLine(products[i].Name);
                    count++;
                }
            }

            if (count == 0)
            {
                Console.WriteLine("No products with low stock.");
            }
        }
    }

    // Mohamed Yasser - STOCK RECORD

    public class StockRecord
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string Action { get; set; }
        public int QuantityChanged { get; set; }
        public DateTime Date { get; set; }

        public StockRecord(string productID, string productName,
                           string action, int quantityChanged)
        {
            ProductID = productID;
            ProductName = productName;
            Action = action;
            QuantityChanged = quantityChanged;
            Date = DateTime.Now;
        }

        public void DisplayRecord()
        {
            Console.WriteLine("\nProduct ID: " + ProductID);
            Console.WriteLine("Product Name: " + ProductName);
            Console.WriteLine("Action: " + Action);
            Console.WriteLine("Quantity Changed: " + QuantityChanged);
            Console.WriteLine("Date: " + Date);
        }
    }

    // Mohamed Nabil - STOCK MANAGER

    public class StockManager
    {
        public int LowStockLimit { get; set; }

        public StockManager()
        {
            LowStockLimit = 5;
        }

        public StockManager(int lowStockLimit)
        {
            LowStockLimit = lowStockLimit;
        }

        public void UpdateStockQuantity(Product product, int amount,
            StockRecord[] records, ref int recordCount)
        {
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            if (amount < 0)
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            if (recordCount >= records.Length)
            {
                Console.WriteLine("Stock history is full.");
                return;
            }

            int difference = amount - product.Quantity;
            product.Quantity = amount;

            records[recordCount] = new StockRecord(
                product.ID, product.Name, "Update", difference);

            recordCount++;

            Console.WriteLine("Quantity updated successfully.");
            CheckLowStock(product);
        }

        public void IncreaseQuantity(Product product, int amount,
            StockRecord[] records, ref int recordCount)
        {
            if (product == null || amount <= 0)
            {
                Console.WriteLine("Invalid product or quantity.");
                return;
            }

            if (recordCount >= records.Length)
            {
                Console.WriteLine("Stock history is full.");
                return;
            }

            product.Quantity += amount;

            records[recordCount] = new StockRecord(
                product.ID, product.Name, "Increase", amount);

            recordCount++;

            Console.WriteLine("Quantity increased successfully.");
            CheckLowStock(product);
        }

        public void DecreaseQuantity(Product product, int amount,
            StockRecord[] records, ref int recordCount)
        {
            if (product == null || amount <= 0)
            {
                Console.WriteLine("Invalid product or quantity.");
                return;
            }

            if (amount > product.Quantity)
            {
                Console.WriteLine("Not enough quantity available.");
                return;
            }

            if (recordCount >= records.Length)
            {
                Console.WriteLine("Stock history is full.");
                return;
            }

            product.Quantity -= amount;

            records[recordCount] = new StockRecord(
                product.ID, product.Name, "Decrease", amount);

            recordCount++;

            Console.WriteLine("Quantity decreased successfully.");
            CheckLowStock(product);
        }

        public void CheckLowStock(Product product)
        {
            if (product != null && product.IsLowStock())
            {
                Console.WriteLine("Low Stock Alert: " + product.Name);
            }
        }
    }

    // Mohamed Yasser - INVENTORY REPORT

    public class InventoryReport
    {
        public void DisplayFullStockReport(Product[] products, int count)
        {
            Console.WriteLine("\nFULL STOCK REPORT ");

            if (count == 0)
            {
                Console.WriteLine("Warehouse is empty.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\nProduct " + (i + 1));
                products[i].DisplayInfo();
            }
        }

        public void DisplayStockHistory(StockRecord[] records, int count)
        {
            Console.WriteLine("\nSTOCK HISTORY ");

            if (count == 0)
            {
                Console.WriteLine("No stock history available.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                records[i].DisplayRecord();
            }
        }
    }
   
   
        public class Program
        {
            static void Main(string[] args)
            {
                Warehouse warehouse = new Warehouse();
                InventoryReport report = new InventoryReport();

                int choice;

                do
                {
                    Console.Clear();

                    Console.WriteLine("================================");
                    Console.WriteLine("     INVENTORY MANAGEMENT");
                    Console.WriteLine("================================");
                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. Remove Product");
                    Console.WriteLine("3. Search Product");
                    Console.WriteLine("4. Display All Products");
                    Console.WriteLine("5. Update Stock");
                    Console.WriteLine("6. Low Stock Alert");
                    Console.WriteLine("7. Stock Report");
                    Console.WriteLine("8. Stock History");
                    Console.WriteLine("9. Exit");
                    Console.WriteLine("================================");
                    Console.Write("Enter your choice: ");

                    if (!int.TryParse(Console.ReadLine(), out choice))
                        choice = 0;

                    Console.Clear();

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter Product ID: ");
                            string id = Console.ReadLine();

                            Console.Write("Enter Product Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Enter Price: ");
                            decimal price;
                            if (!decimal.TryParse(Console.ReadLine(), out price) || price < 0)
                            {
                                Console.WriteLine("Invalid price.");
                                break;
                            }

                            Console.Write("Enter Quantity: ");
                            int quantity;
                            if (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
                            {
                                Console.WriteLine("Invalid quantity.");
                                break;
                            }

                            Console.Write("Enter Minimum Stock Level: ");
                            int minimum;
                            if (!int.TryParse(Console.ReadLine(), out minimum) || minimum < 0)
                            {
                                Console.WriteLine("Invalid minimum stock.");
                                break;
                            }

                            Console.WriteLine("1. Perishable Product");
                            Console.WriteLine("2. Non-Perishable Product");
                            Console.Write("Choose Product Type: ");

                            int type;
                            if (!int.TryParse(Console.ReadLine(), out type))
                            {
                                Console.WriteLine("Invalid type.");
                                break;
                            }

                            Product product;

                            if (type == 1)
                            {
                                Console.Write("Enter Expiry Date: ");
                                DateTime expiryDate;

                                if (!DateTime.TryParse(Console.ReadLine(), out expiryDate))
                                {
                                    Console.WriteLine("Invalid date.");
                                    break;
                                }

                                product = new PerishableProduct(
                                    id, name, price, quantity, minimum, expiryDate);
                            }
                            else if (type == 2)
                            {
                                product = new NonPerishableProduct(
                                    id, name, price, quantity, minimum);
                            }
                            else
                            {
                                Console.WriteLine("Invalid product type.");
                                break;
                            }

                            warehouse.AddProduct(product);
                            break;

                        case 2:
                            Console.Write("Enter Product ID to remove: ");
                            warehouse.RemoveProduct(Console.ReadLine());
                            break;

                        case 3:
                            Console.Write("Enter Product ID or Name: ");
                            string search = Console.ReadLine();

                            Product found = warehouse.SearchByID(search);

                            if (found == null)
                                found = warehouse.SearchByName(search);

                            if (found != null)
                                found.DisplayInfo();
                            else
                                Console.WriteLine("Product not found.");
                            break;

                        case 4:
                            report.DisplayFullStockReport(
                                warehouse.Products, warehouse.ProductCount);
                            break;

                        case 5:
                            Console.Write("Enter Product ID: ");
                            string stockID = Console.ReadLine();

                            Product selected = warehouse.SearchByID(stockID);

                            if (selected == null)
                            {
                                Console.WriteLine("Product not found.");
                                break;
                            }

                            Console.WriteLine("1. Increase Quantity");
                            Console.WriteLine("2. Decrease Quantity");
                            Console.Write("Choose: ");

                            int movement;
                            if (!int.TryParse(Console.ReadLine(), out movement))
                            {
                                Console.WriteLine("Invalid choice.");
                                break;
                            }

                            Console.Write("Enter Quantity: ");
                            int amount;

                            if (!int.TryParse(Console.ReadLine(), out amount) || amount <= 0)
                            {
                                Console.WriteLine("Invalid quantity.");
                                break;
                            }

                            if (movement == 1)
                                warehouse.UpdateStock(stockID, amount, "Add");
                            else if (movement == 2)
                                warehouse.UpdateStock(stockID, amount, "Remove");
                            else
                                Console.WriteLine("Invalid choice.");

                            break;

                        case 6:
                            warehouse.LowStockAlert();
                            break;

                        case 7:
                            report.DisplayFullStockReport(
                                warehouse.Products, warehouse.ProductCount);
                            break;

                        case 8:
                            report.DisplayStockHistory(
                                warehouse.StockRecords, warehouse.RecordCount);
                            break;

                        case 9:
                            Console.WriteLine("Thank you for using the system.");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Try again.");
                            break;
                    }

                    if (choice != 9)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }

                } while (choice != 9);
            }
        }
    }

