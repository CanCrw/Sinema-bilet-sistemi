using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sinema_bilet_sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adınızı  giriniz  : ");
            string ad = Console.ReadLine();
            Console.Write("Yaşınızı giriniz  : ");
            int yas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" ");
            Console.WriteLine("İstediğiniz bilet türünü tuşlayınız ");
            Console.WriteLine("1-Normal");
            Console.WriteLine("2-Öğrenci (24 yaş ve altı)");
            Console.WriteLine("3-VIP");
            Console.WriteLine(" ");
            int bilet = Convert.ToInt32(Console.ReadLine());
            int normal = 300;
            int ogrenci = 180;
            int vip = 500;

            Console.WriteLine(" ");

            if (bilet == 1)
            {
                if (yas < 12)
                {
                    double fiyat = normal / 2;
                    Console.WriteLine("Adınız  :" + ad);
                    Console.WriteLine("Yaşınız : " + yas);
                    Console.WriteLine("Bilet Türünüz : Normal");
                    Console.WriteLine("İndirim Miktari : " + normal / 2);
                    Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                }
                else if (yas > 65)
                {
                    {
                        double fiyat = normal - (normal / 5);
                        Console.WriteLine("Adınız  :" + ad);
                        Console.WriteLine("Yaşınız : " + yas);
                        Console.WriteLine("Bilet Türünüz : Normal");
                        Console.WriteLine("İndirim Miktari : " + (normal / 5));
                        Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                    }

                }
                else
                {
                    double fiyat = normal ;
                    Console.WriteLine("Adınız  :" + ad);
                    Console.WriteLine("Yaşınız : " + yas);
                    Console.WriteLine("Bilet Türünüz : Normal");
                    Console.WriteLine("İndirim Miktari : " );
                    Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                }


            }
           
                if(bilet ==2) 
                { 
                    if (yas < 24 )
                    {
                        if(yas < 12)
                        {
                            double fiyat = ogrenci / 2;
                            Console.WriteLine("Adınız  :" + ad);
                            Console.WriteLine("Yaşınız : " + yas);
                            Console.WriteLine("Bilet Türünüz : Öğrenci");
                            Console.WriteLine("İndirim Miktari : " + ogrenci / 2);
                            Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                        }
                        else 
                        {
                            double fiyat = ogrenci ;
                            Console.WriteLine("Adınız  :" + ad);
                            Console.WriteLine("Yaşınız : " + yas);
                            Console.WriteLine("Bilet Türünüz : Öğrenci");
                            Console.WriteLine("İndirim Miktari : " );
                            Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                        }
                    





                    }
                    else
                    {
                        Console.WriteLine("Öğrenci bileti için yaşınız uygun değil ");
                        
                    }
                }
                if (bilet == 3)
                {
                    if (yas < 12)
                    {
                        double fiyat = vip / 2;
                        Console.WriteLine("Adınız  :" + ad);
                        Console.WriteLine("Yaşınız : " + yas);
                        Console.WriteLine("Bilet Türünüz : Vip");
                        Console.WriteLine("İndirim Miktari : " + vip / 2);
                        Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                    }
                    else if (yas > 65)
                    {
                        double fiyat = vip - (vip / 5);
                        Console.WriteLine("Adınız  :" + ad);
                        Console.WriteLine("Yaşınız : " + yas);
                        Console.WriteLine("Bilet Türünüz : Vip");
                        Console.WriteLine("İndirim Miktari : " + (vip / 5));
                        Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                    }
                else
                {
                    double fiyat = vip - (vip / 5);
                    Console.WriteLine("Adınız  :" + ad);
                    Console.WriteLine("Yaşınız : " + yas);
                    Console.WriteLine("Bilet Türünüz : Vip");
                    Console.WriteLine("İndirim Miktari : " );
                    Console.WriteLine("Ödenecek Son tutar : " + fiyat);
                }
                
            }
        }
    }
}



