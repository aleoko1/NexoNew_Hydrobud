using InsERT.Moria.Sfera;
using System;
using System.Windows;

namespace NexoNew
{
    public sealed class MainWindowViewModel : PropertyChangedNotifier
    {
        private string _baza;
        private bool _czySferaJestUruchomiona;
        private bool _czyTrwaUruchamianieSfery;

        public MainWindowViewModel()
        {
            PostepLadowania = new PostepViewModel()
            {
                BiezacyProcent = 0,
                Opis = string.Empty
            };
        }

        public string Baza
        {
            get => _baza;
            set
            {
                _baza = value; 
                OnPropertyChanged(nameof(Baza));
                OnPropertyChanged(nameof(CzyJestBaza));
            }
        }

        public bool CzyJestBaza => !string.IsNullOrEmpty(Baza);

        public bool CzySferaJestUruchomiona
        {
            get => _czySferaJestUruchomiona;
            set
            {
                _czySferaJestUruchomiona = value;
                OnPropertyChanged(nameof(CzySferaJestUruchomiona));
            }
        }

        public bool CzyTrwaUruchamianieSfery
        {
            get => _czyTrwaUruchamianieSfery;
            set
            {
                _czyTrwaUruchamianieSfery = value;
                OnPropertyChanged(nameof(CzyTrwaUruchamianieSfery));
            }
        }

        public PostepViewModel PostepLadowania { get; }

        public string WersjaSfery => DanePolaczenia.WersjaSfery.ToString(4);

        internal Action<Exception> ExceptionHandler { get; set; }
        internal Uchwyt UchwytDoSfery { get; private set; }

        internal void PolaczZeSfera(DaneDoUruchomieniaSfery daneDoUruchomieniaSfery)
        {
            try
            {
                if (UchwytDoSfery == null)
                {
                    Baza = daneDoUruchomieniaSfery.Baza;
                    CzyTrwaUruchamianieSfery = true;

                    var postep = new PostepLadowaniaSfery(PostepLadowania);
                    UchwytDoSfery = Uchwyty.UtworzNowy(daneDoUruchomieniaSfery, postep);

                    CzySferaJestUruchomiona = true;
                }
            }
            catch (Exception ex) // tymczasowo łapiemy wszystko
            {
                // Spróbuj podejrzeć właściwość "KomunikatUzytkownika" jeśli to wyjątek Sfery
                var komunikatUzytkownika = ex.GetType()
                    .GetProperty("KomunikatUzytkownika")?
                    .GetValue(ex, null)?
                    .ToString();

                var inner = ex.InnerException?.Message;

                MessageBox.Show(
                    $"Błąd logowania do Sfery:\n{ex.Message}"
                  + (komunikatUzytkownika != null ? $"\n\nUżytkownik:\n{komunikatUzytkownika}" : "")
                  + (inner != null ? $"\n\nInner:\n{inner}" : ""),
                    "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                CzyTrwaUruchamianieSfery = false;
            }

        }
    }
}