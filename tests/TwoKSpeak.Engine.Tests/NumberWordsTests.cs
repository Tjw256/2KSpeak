using TwoKSpeak.Engine.Dictation;

namespace TwoKSpeak.Engine.Tests;

public class NumberWordsTests
{
    [Theory]
    [InlineData("You are selling two monitor arms for four hundred fifty crowns.", "You are selling 2 monitor arms for 450 crowns.")]
    [InlineData("Four hundred and fifty, please.", "450, please.")]
    [InlineData("It costs a hundred and twenty dollars.", "It costs 120 dollars.")]
    [InlineData("About forty-five minutes.", "About 45 minutes.")]
    [InlineData("Twenty five people came.", "25 people came.")]
    [InlineData("Two thousand five hundred.", "2500.")]
    [InlineData("Fifteen hundred metres.", "1500 metres.")]
    [InlineData("It sold forty five thousand copies.", "It sold 45,000 copies.")]
    [InlineData("Three million two hundred thousand.", "3,200,000.")]
    [InlineData("Back in nineteen ninety nine.", "Back in 1999.")]
    [InlineData("Since twenty twenty four.", "Since 2024.")]
    [InlineData("It's two point five times faster.", "It's 2.5 times faster.")]
    [InlineData("One hundred percent.", "100 percent.")]
    [InlineData("Twenty one.", "21.")]
    [InlineData("Two, three, four.", "2, 3, 4.")]
    [InlineData("Seven eight nine.", "7 8 9.")]
    [InlineData("Ten minutes later, the twenty first time.", "10 minutes later, the twenty first time.")]
    public void EnglishNumbersBecomeDigits(string input, string expected)
    {
        Assert.Equal(expected, NumberWords.Apply(input));
    }

    [Theory]
    [InlineData("Prodáváš dva monitorové držáky za čtyři sta padesát korun.", "Prodáváš 2 monitorové držáky za 450 korun.")]
    [InlineData("Stojí to dvě stě padesát korun.", "Stojí to 250 korun.")]
    [InlineData("Je mu pětadvacet let.", "Je mu 25 let.")]
    [InlineData("Dvacet jedna.", "21.")]
    [InlineData("Přišlo pět set lidí.", "Přišlo 500 lidí.")]
    [InlineData("Za dva tisíce pět set.", "Za 2500.")]
    [InlineData("Má sto lidí.", "Má 100 lidí.")]
    [InlineData("Čtyřicet pět tisíc korun.", "45 000 korun.")]
    [InlineData("Od tří do pěti.", "Od 3 do 5.")]
    [InlineData("A sto, a pak?", "A 100, a pak?")]
    public void CzechNumbersBecomeDigits(string input, string expected)
    {
        Assert.Equal(expected, NumberWords.Apply(input));
    }

    [Theory]
    [InlineData("The one I want.")]
    [InlineData("One of them is enough.")]
    [InlineData("Zero tolerance.")]
    [InlineData("Thousands of people.")]
    [InlineData("Hundred percent sure.")]
    [InlineData("Jeden z nich.")]
    [InlineData("Jednou to přijde.")]
    [InlineData("Tisíce lidí, tisíc díků.")]
    [InlineData("Hraje set za setem.")]
    [InlineData("Order 66 shipped in 2024.")]
    [InlineData("Someone, anyone, everyone.")]
    public void LeavesWordsThatArentNumbersAlone(string input)
    {
        Assert.Equal(input, NumberWords.Apply(input));
    }

    [Fact]
    public void LoneOneNextToAnotherNumberIsConverted()
    {
        Assert.Equal("Dial 1 2 3.", NumberWords.Apply("Dial one two three."));
    }
}
