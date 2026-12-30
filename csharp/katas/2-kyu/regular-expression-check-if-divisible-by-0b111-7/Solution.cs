public class BinaryRegexp
{
    public static string MultipleOf7()
    {
        var twoToFour = "(?:0|11)";
        var fourToTwo = "(?:1|00)";
        var fourToThree = $"(?:{fourToTwo}{twoToFour})*(?:01|{fourToTwo}10)";
        var twoToThree = $"(?:10|{twoToFour}{fourToThree})";
        var oneToThree = $"(?:1|0{twoToThree})";
        var threeToThree = $"01*0(?:0|1{fourToThree})";

        return $@"\A(?:0|1{oneToThree}(?:{threeToThree})*1)+\z";
    }
}
