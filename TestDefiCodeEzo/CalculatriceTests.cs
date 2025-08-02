using TestDefiCodeEzo;
using NUnit.Framework;
using System;
using DefiCodeEzo.ViewModel;


namespace TestDefiCodeEzo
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
        public void ExecuterCalcul_Calcule_Expression(string expression, string attendu)
        {
            var vm = new MainViewModel();
            vm.Calcul = expression;

            vm.CalculerCommand.Execute(null);

            Assert.AreEqual(attendu, vm.Resultat);



            [Test]
        public void Division_By_Zero_Should_Throw()
        {
            Assert.Throws<Exception>(() => _calculatrice.Calculer("1/0"));
        }
    }
}
}
