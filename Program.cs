using JurnalModul5_Muh_Aqsa_Sirojudin_103082400004;

SimpleDatabase<double> db = new SimpleDatabase<double>();
db.AddNewData(10.0);
db.AddNewData(30.0);
db.AddNewData(4.0);

db.PrintAllData();

Console.ReadLine();