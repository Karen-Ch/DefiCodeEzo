using NUnit.Framework;
using DefiCodeEzo;

namespace DefiCodeEzo.Tests.ViewModel
{

    public class MainViewModelTests
    {
        [TestCase("1+1", "2")]
        [TestCase("1 + 2", "3")]
        [TestCase("1 + -1", "0")]
        [TestCase("-1 - -1", "0")]
        [TestCase("5-4", "1")]
        [TestCase("5*2", "10")]
        [TestCase("(2+5)*3", "21")]
        [TestCase("10/2", "5")]
        [TestCase("2+2*5+5", "17")]
        [TestCase("2.8*3-1", "7.4")]
        [TestCase("2^8", "256")]
        [TestCase("2^8*5-1", "1279")]
        [TestCase("sqrt(4)", "2")]
        public void ExecuterCalcul_ExpressionDonnee_ResultatAttendu(string expression, string resultatAttendu)
        {  
            var vm = new DefiCodeEzo.ViewModel.MainViewModel();
            vm.Calcul = expression;
       
            vm.CalculerCommand.Execute(null);

            Assert.That(vm.Resultat, Is.EqualTo(resultatAttendu));
        }

        [Test]
        public void Division_Par_Zero_Doit__Afficher_Erreur()
        {
            var vm = new DefiCodeEzo.ViewModel.MainViewModel();
            vm.Calcul = "1/0";
            vm.CalculerCommand.Execute(null);
            Assert.That(vm.Resultat, Is.EqualTo("Erreur : division par zéro"));
        }
    }
}
