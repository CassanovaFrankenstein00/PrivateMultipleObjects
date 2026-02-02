namespace PrivateMultipleObjects
{
    class Company
    {
        private int _Id;
        private string _Name;
        private int _Age;
        private string _Location;
        public Company()
        {
            _Id = 0;
            _Name = string.Empty;
            _Age = 0;
            _Location = string.Empty;
        }
        public Company(int id, string name, int age, string location)
        {
            _Id = id;
            _Name = name;
            _Age = age;
            _Location = location;
        }
        public int getID(){ return _Id; }
        public string getName() { return _Name; }
        public int getAge() { return _Age; }
        public string getLocation() { return _Location; }
        public void setID(int id) { _Id = id; }
        public void setName(string name) { _Name = name;}
        public void setAge(int age) { _Age = age;}
        public void setLocation(string location) { _Location = location;}
        public virtual void addChange()
        {
            Console.Write("ID= ");
            setID(int.Parse(Console.ReadLine()));
            Console.Write("Name= ");
            setName(Console.ReadLine());
            Console.Write("Age= ");
            setAge(int.Parse(Console.ReadLine()));
            Console.Write("Location= ");
            setLocation(Console.ReadLine());
        }
        public virtual void print()
        {
            Console.WriteLine();
            Console.WriteLine($"           ID: {getID()}");
            Console.WriteLine($"         Name: {getName()}");
            Console.WriteLine($"          Age: {getAge()}");
            Console.WriteLine($"     Location: {getLocation()}");
        }
        class OilCompany : Company
        {
            private double _GrossRevenue;
            private string _Industry;
            public OilCompany()
            : base()
            {
                _GrossRevenue = 0.0;
                _Industry = string.Empty;
            }
            public OilCompany(int id, string name, int age, string location, double grossRevenue, string industry)
                : base(id,name,age,location)
            {
                _GrossRevenue = grossRevenue;
                _Industry = industry;
            }
            public double getGrossRevenue() { return _GrossRevenue; }
            public string getIndustry() { return _Industry; }
            public void setGrossRevenue(double grossRevenue) { _GrossRevenue = grossRevenue; }
            public void setIndustry(string industry) { _Industry = industry; }
            public override void addChange()
            {
                base.addChange();
                Console.Write("Gross Revenue= ");
                setGrossRevenue(double.Parse(Console.ReadLine()));
                Console.Write("Industry= ");
                setIndustry(Console.ReadLine());
            }
            public override void print()
            {
                base.print();
                Console.WriteLine($"Gross Revenue: {getGrossRevenue()}");
                Console.WriteLine($"     Industry: {getIndustry()}");
            }

        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("How many Companies do you want to enter?");
            int maxComps;
            while (!int.TryParse(Console.ReadLine(), out maxComps))
                Console.WriteLine("Please enter a whole number");
            // array of base class
            Company[] company1 = new Company[maxComps];
            Console.WriteLine("How many oil companies do you want to enter?");
            int maxOilComp;
            while (!int.TryParse(Console.ReadLine(), out maxOilComp))
                Console.WriteLine("Please enter a whole number");
            // array of derived class
            OilCompany[] oilComp = new OilCompany[maxOilComp];

            int choice, rec, type;
            int compCounter = 0, oilCompCounter = 0;
            choice = Menu();
            while (choice != 4)
            {
                Console.WriteLine("1 for Oil Company or 2 for Company");
                while (!int.TryParse(Console.ReadLine(), out type))
                    Console.WriteLine("1 for Oil Company or 2 for Company");
                try
                {
                    switch (choice)
                    {
                        case 1: // Add
                            if (type == 1) //Oil Company
                            {
                                if (oilCompCounter <= maxOilComp)
                                {
                                    oilComp[oilCompCounter] = new OilCompany(); // places an object in the array instead of null
                                    oilComp[oilCompCounter].addChange();
                                    oilCompCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of oil companies has been added");

                            }
                            else //Company
                            {
                                if (compCounter <= maxComps)
                                {
                                    company1[compCounter] = new Company(); // places an object in the array instead of null
                                    company1[compCounter].addChange();
                                    compCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of companies has been added");
                            }

                            break;
                        case 2: //Change
                            Console.Write("Enter the record number you want to change: ");
                            while (!int.TryParse(Console.ReadLine(), out rec))
                                Console.Write("Enter the record number you want to change: ");
                            rec--;  // subtract 1 because array index begins at 0
                            if (type == 1) //Oil Company
                            {
                                while (rec > oilCompCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.Write("Enter the record number you want to change: ");
                                    rec--;
                                }
                                oilComp[rec].addChange();
                            }
                            else // Company
                            {
                                while (rec > compCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.Write("Enter the record number you want to change: ");
                                    rec--;
                                }
                                company1[rec].addChange();
                            }
                            break;
                        case 3: // Print All
                            if (type == 1) //Oil Company
                            {
                                for (int i = 0; i < oilCompCounter; i++)
                                    oilComp[i].print();
                            }
                            else // Company
                            {
                                for (int i = 0; i < compCounter; i++)
                                    company1[i].print();
                            }
                            break;
                        default:
                            Console.WriteLine("You made an invalid selection, please try again");
                            break;
                    }
                }


                catch (IndexOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                choice = Menu();

            }
        }
    
        private static int Menu()
        {
            Console.WriteLine("Please make a selection from the menu");
            Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            int selection = 0;
            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                    Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            return selection;
        }
    }
}
