
// sual 1 Verilmiş 3 rəqəmli ədədin rəqəmlərinin cəmini, hasilini və ədədi ortasını tapan proqram tərtib edin.
//string eded = Console.ReadLine();
//int cem = 0;
//int hasil = 1;
//double average = 0; 

//for (int i = 0; i < eded.Length; i++)
//{
//    cem += (eded[i]-'0');
//    hasil *= (eded[i] - '0');
//}
//average = Convert.ToDouble(cem) / eded.Length;
//Console.WriteLine("verilmis ededin reqemleri cemi: " + cem);
//Console.WriteLine("verilmis ededin reqemleri hasil: " + hasil);
//Console.WriteLine("verilmis ededin reqemlerinin ededi ortasi: " + average);


//2.Verilmiş ədədin bölənlərinin sayını tapan proqram tərtib edin.
//int eded = 12;
//int bolenlerinSayi = 0;
//for (int i = 1; i <= eded; i++)
//{
//    if (eded % i == 0)
//    {
//        bolenlerinSayi++;

//    }
//}
//Console.WriteLine("verilmis ededin bolenlerinin sayi: " + bolenlerinSayi);

//3.1 sampleNews mətnində olan boşluqların sayını təyin edən proqram yazın.

//string sampleNews = "As software developers, the natural tendency is to start developing applications based on your own hands-on experience and knowledge right away. However, overtime issues in the application arise, adaptations to changes, and new features happen.";

//int say = 0;

//for (int i = 0; i < sampleNews.Length; i++)
//{
//    if (sampleNews[i] == ' ')
//    {
//        say++;
//    }
//}

//Console.WriteLine("Bosluqlarin sayi: " + say);


//3.2 sampleNews mətnində olan vergül və nöqtələrin sayını təyin edən proqram yazın.
//string sampleNews = "As software developers, the natural tendency is to start developing applications based on your own hands-on experience and knowledge right away. However, overtime issues in the application arise, adaptations to changes, and new features happen.";
//int vergulSayi = 0;
//int noqtelerinSayi = 0;
//for (int i = 0; i < sampleNews.Length; i++)
//{
//    if (sampleNews[i] == ',')
//    {
//        vergulSayi++;
//    }
//    else if (sampleNews[i] == '.')
//    {
//        noqtelerinSayi++;
//    }
//}
//Console.WriteLine("vergullerin sayi: "+vergulSayi);
//Console.WriteLine("noqtelerin sayi: "+noqtelerinSayi);

//3.3 sampleNews mətnində neçə hərf olduğunu tapan proqram yazın(vergül,noqte ve boşluqlar nezere alınmasın.)
//string sampleNews = "As software developers, the natural tendency is to start developing applications based on your own hands-on experience and knowledge right away. However, overtime issues in the application arise, adaptations to changes, and new features happen.";
//int herfSayi = 0;
//for (int i = 0;i<sampleNews.Length; i++)
//{
//    if (sampleNews[i] != ' ' && sampleNews[i] != ',' && sampleNews[i] != '.')
//    {
//        herfSayi++;
//    }
//}
//Console.WriteLine("herflerin sayi: " + herfSayi);



//3.4 sampleNews mətnində neçə söz olduğunu tapan proqram yazın.
//string sampleNews = "As software developers, the natural tendency is to start developing applications based on your own hands-on experience and knowledge right away.";
//int sozSayi = 1;
//for (int i = 0; i < sampleNews.Length; i++)
//{
//    if (sampleNews[i] == ' ')
//    {
//        sozSayi++;
//    }
//}
//Console.WriteLine("Sozlerin sayi: " + sozSayi);


//string[] sozler = sampleNews.Split(' ');
//Console.WriteLine("Sozlerin sayi: " + sozler.Length);


//const fruits = ["alma", "banan", "qarpız", "portağal", "ananas", "nar"]  array daxilindəki ən uzun sözü tapan alqoritm yazın

//string[] fruits = ["alma", "banan", "qarpız", " portağal  ", "ananas", "nar"];
//string enUzunSoz = fruits[0];
//for (int i = 0; i < fruits.Length; i++)
//{
//    if (fruits[i].Length>enUzunSoz.Length)
//    {
//        enUzunSoz = fruits[i];
//    }
//}
//Console.WriteLine(enUzunSoz);



    



































































