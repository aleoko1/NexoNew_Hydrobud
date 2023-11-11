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

        internal static DaneDoUruchomieniaSfery PodajDaneDoUruchomienia(DanePolaczenia danePolaczenia)
        {
            var dane = new DaneDoUruchomieniaSfery()
            {
                DanePolaczenia = danePolaczenia,
                Produkt = ProductId.Subiekt,
                LoginNexo = "Szef",
                HasloNexo = "robocze"
            };
            return dane;
        }

        internal static DaneDoUruchomieniaSfery PodajDomyslneDaneDoUruchomienia()
        {
            var dane = new DaneDoUruchomieniaSfery()
            {
                Serwer = "(local)\\INSERTNEXO",
                Baza = "Nexo_Demo_2",
                Produkt = ProductId.Subiekt,
                LoginNexo = "Szef",
                HasloNexo = "robocze"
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {


            foreach (DataRowView dr in main_grd.ItemsSource)
            {
                if (dr.Row[0] is true)
                {
                    Console.WriteLine("yes");
                    string zestawNr = dr.Row[1].ToString();
                    string ConString = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;

                    string CmdString = string.Empty;


                    DataSet ds = new DataSet();
                    using (SqlConnection connection = new SqlConnection(ConString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand("select Symbol, Ilość1 from ListaDoOferties where CalcId = @zestawNr and Ilość1 > 0", connection))
                        {
                            command.Parameters.Add(new SqlParameter("zestawNr", zestawNr));



                            SqlDataAdapter da = new SqlDataAdapter(command);
                            da.Fill(ds);
                            Console.WriteLine(ds.Tables[0].Rows[0].ItemArray[0].ToString());

                        }


                    }















                }
                else
                {
                    Console.WriteLine("no");
                }
            }




            //DataRowView dataRowView = (DataRowView)main_grd.SelectedItem;
            //if (dataRowView != null)
            //{
            //    var ID = dataRowView.Row[0];
            //}
            //else
            //{

            //}

        }
    }
}