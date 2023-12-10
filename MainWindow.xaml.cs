using InsERT.Moria.Klienci;
using InsERT.Moria.ModelDanych;
using InsERT.Moria.Sfera;
using InsERT.Mox.Product;
using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Windows;
using System.Configuration;
using System.Windows.Controls;

namespace NexoNew
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FillDataGrid();
            ViewModel = new MainWindowViewModel
            {
                ExceptionHandler = HandleException
            };

            DataContext = ViewModel;
            main_grd.Visibility = Visibility.Hidden;
            Prześlij.Visibility = Visibility.Hidden;
            txb_szukaj.Visibility = Visibility.Hidden;
            txb_wynikSzukaj.Visibility = Visibility.Hidden;
            btn_szukaj.Visibility = Visibility.Hidden;
            btn_szukaj1.Visibility = Visibility.Hidden;
            txb_szukaj1.Visibility = Visibility.Hidden;
            txb_Number.Visibility = Visibility.Hidden;
            main_grd.CanUserAddRows = false;


        }

        public MainWindowViewModel ViewModel { get; }

        private void FillDataGrid()

        {

            string ConString = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;

            string CmdString = string.Empty;

            using (SqlConnection con = new SqlConnection(ConString))

            {

                CmdString = "SELECT TemporaryBool, CalculatorId, Nazwa FROM dbo.Calculators ORDER BY CalculatorId DESC";

                SqlCommand cmd = new SqlCommand(CmdString, con);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable("Calculators");

                sda.Fill(dt);

                main_grd.ItemsSource = dt.DefaultView;

            }

        }



        internal static DanePolaczenia OdbierzDanePolaczeniaZInsLauncher()
        {
            var commandLineArguments = Environment.GetCommandLineArgs();
            if (commandLineArguments != null && commandLineArguments.Contains(@"/UruchomionePrzezInsLauncher"))
            {
                //pobieramy parametry podane przez Launcher
                return DanePolaczenia.Odbierz();
            }

            return null;
        }

        internal DaneDoUruchomieniaSfery PodajDaneDoUruchomienia(DanePolaczenia danePolaczenia)
        {

            string login = txb_login.Text;
            string haslo = txb_haslo.Password;
            var dane = new DaneDoUruchomieniaSfery()
            {

                DanePolaczenia = danePolaczenia,
                Produkt = ProductId.Gestor,
                LoginNexo = login,
                HasloNexo = haslo
            };
            return dane;
        }

        internal DaneDoUruchomieniaSfery PodajDomyslneDaneDoUruchomienia()
        {

            string login = txb_login.Text;
            string haslo = txb_haslo.Password;
            var dane = new DaneDoUruchomieniaSfery()
            {
                Serwer = "192.168.6.12\\insertgt",
                Baza = "Nexo_GOLDTRADE",
                Produkt = ProductId.Gestor,
                LoginNexo = login,
                HasloNexo = haslo,
                LoginSql = "sa",
                HasloSql = "Hydrobud2019!"
            };
            return dane;
        }

        private void HandleException(Exception e)
        {
            _ = MessageBox.Show(e.ToString());
        }

        private void PolaczButton_Click(object sender, RoutedEventArgs e)
        {
            DaneDoUruchomieniaSfery daneDoUruchomieniaSfery;

            var danePolaczenia = OdbierzDanePolaczeniaZInsLauncher();
            if (danePolaczenia != null)
            {
                daneDoUruchomieniaSfery = PodajDaneDoUruchomienia(danePolaczenia);
            }
            else
            {
                daneDoUruchomieniaSfery = PodajDomyslneDaneDoUruchomienia();
            }

            ViewModel.PolaczZeSfera(daneDoUruchomieniaSfery);
            if (Infos.Text == "Połączenie ze Sferą jest aktywne")
            {
                main_grd.Visibility = Visibility.Visible;
                Prześlij.Visibility = Visibility.Visible;
                txb_szukaj.Visibility = Visibility.Visible;
                btn_szukaj1.Visibility = Visibility.Visible;
                txb_wynikSzukaj.Visibility = Visibility.Visible;
                btn_szukaj.Visibility = Visibility.Visible;
                btn_szukaj1.Visibility = Visibility.Visible;
                txb_login.Visibility = Visibility.Hidden;
                txb_haslo.Visibility = Visibility.Hidden;
                lbl_login.Visibility = Visibility.Hidden;
                lbl_haslo.Visibility = Visibility.Hidden;
            }


        }

        public void DodajTowar()
        {

            var sfera = ViewModel.UchwytDoSfery.Asortymenty();
            var first = sfera.Dane.Wszystkie().ToList();
            var oferta = ViewModel.UchwytDoSfery.Oferty();
            var firstoffer = oferta.Dane.Wszystkie().ToList();



            var asortymenty = ViewModel.UchwytDoSfery.Asortymenty();
            var szablony = ViewModel.UchwytDoSfery.SzablonyAsortymentu();


            var dokumentyOferty = ViewModel.UchwytDoSfery.Oferty();
            var konfFs = ViewModel.UchwytDoSfery.Konfiguracje().DaneDomyslne.Oferta;
            var podmioty = ViewModel.UchwytDoSfery.Podmioty();



            using (var of = dokumentyOferty.Utworz(konfFs))
            {
                var klient = podmioty.Dane.Pierwszy(p => p.NIP == "8521589666");
                of.Dane.Podmiot = klient;
                //string nazwaWariantu = "Wariant 1bc";
                //of.DodajNowyWariant(nazwaWariantu);
                //PozycjaDokumentu nowaPozycja = new PozycjaDokumentu();
                //nowaPozycja.LP = 1;
                //nowaPozycja.Ilosc = 1;
                //nowaPozycja.Cena.NettoPrzedRabatem = 666;
                PozycjaDokumentu nowaPozycja = new PozycjaDokumentu();
                var asortyment = asortymenty.Dane.Wszystkie(t => t.Symbol == "BANAW200").First();
                nowaPozycja = of.Pozycje.Dodaj(asortyment, 1m, asortyment.JednostkaSprzedazy);
                AspektWariantu wariant = new AspektWariantu();
                wariant = of.Where(n => n.Nazwa == "Wariant 1").FirstOrDefault();
                of.DodajPozycjeDoWariantu(wariant, nowaPozycja);

                PozycjaDokumentu nowaPozycja1 = new PozycjaDokumentu();
                var asortyment1 = asortymenty.Dane.Wszystkie(t => t.Symbol == "ZELALGI").First();
                nowaPozycja1 = of.Pozycje.Dodaj(asortyment1, 5m, asortyment1.JednostkaSprzedazy);
                AspektWariantu wariant1 = new AspektWariantu();
                wariant1 = of.Where(n => n.Nazwa == "Wariant 1").FirstOrDefault();
                of.DodajPozycjeDoWariantu(wariant1, nowaPozycja1);



                string nazwaWariantu = "Wariant 2";
                of.DodajNowyWariant(nazwaWariantu);


                PozycjaDokumentu nowaPozycja2 = new PozycjaDokumentu();
                var asortyment2 = asortymenty.Dane.Wszystkie(t => t.Symbol == "BANAW200").First();
                nowaPozycja2 = of.Pozycje.Dodaj(asortyment2, 1m, asortyment2.JednostkaSprzedazy);
                AspektWariantu wariant2 = new AspektWariantu();
                wariant2 = of.Where(n => n.Nazwa == "Wariant 2").FirstOrDefault();
                of.DodajPozycjeDoWariantu(wariant2, nowaPozycja2);





                //var SprawdźNowaPozycja = nowaPozycja;

                //var wariant = of.Dane.Warianty.Where(n=>n.Nazwa == "Wariant 1bc").FirstOrDefault();


                //    of.DodajPozycjeDoWariantu(wariant, nowaPozycja);




                Console.Write("Zapis ");
                if (of.Zapisz())
                {
                    Console.WriteLine(of.Dane.NumerWewnetrzny.PelnaSygnatura);
                }

                else
                {
                    var bledy = of.PobierzKomunikatyBledow();
                    Console.WriteLine("Błędy: ", bledy);

                }


            }



            //using (var towarBO = asortymenty.Utworz())
            //{
            //    towarBO.WypelnijNaPodstawieSzablonu(szablony.DaneDomyslne.Towar);
            //    towarBO.Dane.Symbol = "SUPERTOWAR";
            //    towarBO.Dane.Nazwa = "SuperTowar 1";

            //    if (!towarBO.Zapisz())
            //    {
            //        towarBO.PobierzKomunikatyBledow();
            //    }
            //}




        }



        //public void DodajPozycję()
        //{

        //    var oferta = ViewModel.UchwytDoSfery.Oferty();
        //    var oferta1 = oferta.Dane.Wszystkie().ToList();
        //    var oferta2 = oferta1.Where(n => n.Id == 100128).FirstOrDefault();
        //    var asortymenty = ViewModel.UchwytDoSfery.Asortymenty();
        //    //var oferta = dokumentyOferty.Dane.Wszystkie().Where(n=>n.)

        //    PozycjaDokumentu nowaPozycja = new PozycjaDokumentu();
        //    Asortyment asortyment = new Asortyment();
        //    asortyment = asortymenty.Dane.Wszystkie().Where(n => n.Id == 100000).FirstOrDefault();

        //    nowaPozycja.Id = 100518;
        //    nowaPozycja.LP = 2;
        //    nowaPozycja.Ilosc = 222;
        //    nowaPozycja.AsortymentAktualny = asortyment;


        //    var of = oferta.Znajdz(oferta2);

        //    var wariant = oferta2.Warianty.Where(n => n.Nazwa == "Wariant 1bc").FirstOrDefault();

        //    var checkNowaPozycja = nowaPozycja;

        //    of.DodajPozycjeDoWariantu(wariant, nowaPozycja);
        //}




        private void UruchomButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.UchwytDoSfery != null)
            {
                //var okno = ViewModel.UchwytDoSfery.PodajObiektTypu<IPodmiotOkno>();
                DodajTowar();
                //DodajPozycję();

                //var okno = ViewModel.UchwytDoSfery.PodajObiektTypu<IOfertaOkno>();
                //_ = okno.Wybierz();
            }
        }


        private void dodajOfertę()
        {
            string login = txb_login.Text;
            string haslo = txb_haslo.Password;
            DanePolaczenia danePolaczenia = DanePolaczenia.Jawne("192.168.6.12\\insertgt", "Nexo_GOLDTRADE", uzytkownikSerwera: "sa", hasloUzytkownikaSerwera: "Hydrobud2019!");
            MenedzerPolaczen mp = new MenedzerPolaczen();
            Uchwyt sfera = mp.Polacz(danePolaczenia, ProductId.Gestor);
            sfera.ZalogujOperatora(login, haslo);



            var sfera1 = sfera.Asortymenty();
            var first = sfera1.Dane.Wszystkie().ToList();
            var oferta = sfera.Oferty();
            var firstoffer = oferta.Dane.Wszystkie().ToList();
            var asortymenty = sfera.Asortymenty();
            var szablony = sfera.SzablonyAsortymentu();
            var dokumentyOferty = sfera.Oferty();
            var konfFs = sfera.Konfiguracje().DaneDomyslne.Oferta;
            var podmioty = sfera.Podmioty();
            int wariant_1 = 1;
            var klient = podmioty.Dane.Pierwszy(p => p.NIP == txb_Number.Text);


            if (klient != null && txb_wynikSzukaj.Text != "Nie znaleziono klienta o takim numerze lub symbolu")
            {
                using (var of = dokumentyOferty.Utworz(konfFs))
                {

                    of.Dane.Podmiot = klient;
                    foreach (DataRowView dr in main_grd.ItemsSource)
                    {
                        if (dr.Row[0] is true)
                        {


                            Console.WriteLine("yes");




                            string zestawNr = dr.Row[1].ToString();
                            string ConString = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;

                            string CmdString = string.Empty;
                            string wariant_1a = "Wariant " + wariant_1.ToString();
                            string nazwaWariantu = wariant_1a;
                            if (nazwaWariantu != "Wariant 1")
                            {
                                of.DodajNowyWariant(nazwaWariantu);
                            };
                            DataSet ds = new DataSet();
                            using (SqlConnection connection = new SqlConnection(ConString))
                            {
                                connection.Open();
                                using (SqlCommand command = new SqlCommand("select Symbol, Ilość1 from ListaDoOferties where CalcId = @zestawNr and Ilość1 > 0", connection))
                                {
                                    command.Parameters.Add(new SqlParameter("zestawNr", zestawNr));



                                    SqlDataAdapter da = new SqlDataAdapter(command);
                                    da.Fill(ds);
                                    int dsCount = ds.Tables[0].Rows.Count;


                                    for (int i = 0; i < dsCount; i++)
                                    {
                                        Console.WriteLine(ds.Tables[0].Rows[i].ItemArray[0].ToString());
                                        Console.WriteLine(ds.Tables[0].Rows[i].ItemArray[1].ToString());
                                        string asortymenta = (ds.Tables[0].Rows[i].ItemArray[0].ToString());
                                        decimal ilość = Convert.ToDecimal(ds.Tables[0].Rows[i].ItemArray[1].ToString());

                                        if (wariant_1a == "Wariant 1")
                                        {
                                            PozycjaDokumentu nowaPozycja = new PozycjaDokumentu();
                                            var asortyment = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja = of.Pozycje.Dodaj(asortyment, ilość, asortyment.JednostkaSprzedazy);
                                            AspektWariantu wariant = new AspektWariantu();
                                            wariant = of.Where(n => n.Nazwa == "Wariant 1").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant, nowaPozycja);
                                        }
                                        else if (wariant_1a == "Wariant 2")
                                        {
                                            PozycjaDokumentu nowaPozycja1 = new PozycjaDokumentu();
                                            var asortyment1 = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja1 = of.Pozycje.Dodaj(asortyment1, ilość, asortyment1.JednostkaSprzedazy);
                                            AspektWariantu wariant1 = new AspektWariantu();
                                            wariant1 = of.Where(n => n.Nazwa == "Wariant 2").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant1, nowaPozycja1);
                                        }
                                        else if (wariant_1a == "Wariant 3")
                                        {
                                            PozycjaDokumentu nowaPozycja2 = new PozycjaDokumentu();
                                            var asortyment2 = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja2 = of.Pozycje.Dodaj(asortyment2, ilość, asortyment2.JednostkaSprzedazy);
                                            AspektWariantu wariant2 = new AspektWariantu();
                                            wariant2 = of.Where(n => n.Nazwa == "Wariant 3").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant2, nowaPozycja2);
                                        }
                                        else if (wariant_1a == "Wariant 4")
                                        {
                                            PozycjaDokumentu nowaPozycja3 = new PozycjaDokumentu();
                                            var asortyment3 = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja3 = of.Pozycje.Dodaj(asortyment3, ilość, asortyment3.JednostkaSprzedazy);
                                            AspektWariantu wariant3 = new AspektWariantu();
                                            wariant3 = of.Where(n => n.Nazwa == "Wariant 4").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant3, nowaPozycja3);
                                        }
                                        else if (wariant_1a == "Wariant 5")
                                        {
                                            PozycjaDokumentu nowaPozycja4 = new PozycjaDokumentu();
                                            var asortyment4 = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja4 = of.Pozycje.Dodaj(asortyment4, ilość, asortyment4.JednostkaSprzedazy);
                                            AspektWariantu wariant4 = new AspektWariantu();
                                            wariant4 = of.Where(n => n.Nazwa == "Wariant 5").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant4, nowaPozycja4);
                                        }
                                        else if (wariant_1a == "Wariant 6")
                                        {
                                            PozycjaDokumentu nowaPozycja5 = new PozycjaDokumentu();
                                            var asortyment5 = asortymenty.Dane.Wszystkie(t => t.Symbol == asortymenta).First();
                                            nowaPozycja5 = of.Pozycje.Dodaj(asortyment5, ilość, asortyment5.JednostkaSprzedazy);
                                            AspektWariantu wariant5 = new AspektWariantu();
                                            wariant5 = of.Where(n => n.Nazwa == "Wariant 6").FirstOrDefault();
                                            of.DodajPozycjeDoWariantu(wariant5, nowaPozycja5);
                                        }


                                        //PozycjaDokumentu nowaPozycja1 = new PozycjaDokumentu();
                                        //var asortyment1 = asortymenty.Dane.Wszystkie(t => t.Symbol == "ZELALGI").First();
                                        //nowaPozycja1 = of.Pozycje.Dodaj(asortyment1, 5m, asortyment1.JednostkaSprzedazy);
                                        //AspektWariantu wariant1 = new AspektWariantu();
                                        //wariant1 = of.Where(n => n.Nazwa == "Wariant 1").FirstOrDefault();
                                        //of.DodajPozycjeDoWariantu(wariant1, nowaPozycja1);


                                    }


                                }


                            }
                            wariant_1++;


                        }
                        else
                        {
                            Console.WriteLine("no");
                        }
                    }

                    Console.Write("Zapis ");
                    if (of.Zapisz())
                    {
                        Console.WriteLine(of.Dane.NumerWewnetrzny.PelnaSygnatura);
                        MessageBox.Show("Oferta " + of.Dane.NumerWewnetrzny.PelnaSygnatura + " została zapisana", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Information);
                        foreach (DataRowView dr in main_grd.ItemsSource)
                        {
                            dr[0] = false;
                        }
                        //Prześlij.IsEnabled = true;
                        //Prześlij.Content = "Prześlij";
                    }

                    else
                    {
                        var bledy = of.PobierzKomunikatyBledow();
                        Console.WriteLine("Błędy: ", bledy);

                    }





                }

            }
            else
            {

                MessageBox.Show("Podaj podmiot", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Information);
                //Prześlij.IsEnabled = true;
                //Prześlij.Content = "Prześlij";


            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Prześlij.IsEnabled = false;
            //Prześlij.Content = "Przesyłanie oferty...";
            dodajOfertę();

        }

        public void szukaj()
        {

            //btn_szukaj.IsEnabled = false;
            //btn_szukaj.Content = "Szukam...";

            string login = txb_login.Text;
            string haslo = txb_haslo.Password;

            DanePolaczenia danePolaczenia = DanePolaczenia.Jawne("192.168.6.12\\insertgt", "Nexo_GOLDTRADE", uzytkownikSerwera: "sa", hasloUzytkownikaSerwera: "Hydrobud2019!");
            MenedzerPolaczen mp = new MenedzerPolaczen();
            Uchwyt sfera = mp.Polacz(danePolaczenia, ProductId.Gestor);
            sfera.ZalogujOperatora(login, haslo);
            //var sfera = ViewModel.UchwytDoSfery.Asortymenty();
            //var first = sfera.Dane.Wszystkie().ToList();
            //var oferta = ViewModel.UchwytDoSfery.Oferty();
            //var firstoffer = oferta.Dane.Wszystkie().ToList();
            //var asortymenty = ViewModel.UchwytDoSfery.Asortymenty();
            //var szablony = ViewModel.UchwytDoSfery.SzablonyAsortymentu();
            //var dokumentyOferty = ViewModel.UchwytDoSfery.Oferty();
            //var konfFs = ViewModel.UchwytDoSfery.Konfiguracje().DaneDomyslne.Oferta;
            //var podmioty = ViewModel.UchwytDoSfery.Podmioty();
            var podmioty = sfera.Podmioty();

            var klient = podmioty.Dane.Pierwszy(p => p.NIP == txb_szukaj.Text || p.Sygnatura.PelnaSygnatura == txb_szukaj.Text);
            txb_Number.Text = txb_szukaj.Text;
            if (klient != null && klient.NIP != "" && klient.Sygnatura.PelnaSygnatura != "")
            {
                txb_wynikSzukaj.Text = klient.NazwaSkrocona.ToString() + ", " + klient.AdresPodstawowy.Linia1.ToString() + ", " + klient.AdresPodstawowy.Linia2.ToString();
                //btn_szukaj.IsEnabled = true;
                //btn_szukaj.Content = "Szukaj NIP/ PESEL / Nr";
            }
            else
            {
                txb_wynikSzukaj.Text = "Nie znaleziono klienta o takim numerze, symbolu";
                //btn_szukaj.IsEnabled = true;
                //btn_szukaj.Content = "Szukaj NIP/ PESEL / Nr";

            }
        }

        private void Szukaj_Click(object sender, RoutedEventArgs e)
        {
            szukaj();
        }


        private void FillDataGrid1()

        {
            string szukaj = txb_szukaj1.Text;


            string ConString = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;

            string CmdString = string.Empty;

            using (SqlConnection con = new SqlConnection(ConString))

            {

                CmdString = "SELECT TemporaryBool, CalculatorId, Nazwa FROM dbo.Calculators WHERE Nazwa LIKE @Szukaj ORDER BY CalculatorId DESC";

                SqlCommand cmd = new SqlCommand(CmdString, con);
                cmd.Parameters.AddWithValue("@Szukaj", "%" + szukaj + "%");
                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable("Calculators");

                sda.Fill(dt);

                main_grd.ItemsSource = dt.DefaultView;

            }

        }






        private void Szukaj1_Click(object sender, RoutedEventArgs e)
        {
            FillDataGrid1();
        }
    }
}