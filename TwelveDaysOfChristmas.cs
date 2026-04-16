//********************************************************************************/
//	Name: Leah Barlow
//	Date: 04/02/2026 
//********************************************************************************/
public class TwelveDaysOfChristmas {
    static void Main() {
        // String array of each day's gift
        string[] gifts = {
            "a partridge in a pear tree",
            "two turtle doves",
            "three French hens",
            "four calling birds",
            "five golden rings",
            "six geese a-laying",
            "seven swans a-swimming",
            "eight maids a-milking",
            "nine ladies dancing",
            "ten lords a-leaping",
            "eleven pipers piping",
            "twelve drummers drumming"
        };

        // Program purpose output kindly provided by your instructor 
        Console.WriteLine("T h e  T w e l v e  D a y s  o f  C h r i s t m a s");
        Console.WriteLine("======== Programmatically generated lyrics ========\n");

        // String array for days
        string[] days = {
            "1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th", "10th", "11th", "12th"
        };

        // days
        for (int i = 0; i < gifts.Length; i++) {
            Console.WriteLine($"On the {days[i]} day of Christmas my true love gave to me...");
            // gift loop 
            for (int j = i; j >= 0; j--) {
                Console.Write(new string(' ', i - j + 1));

                if (i == 0) {
                    Console.WriteLine(gifts[j] + ".");
                } else if(j == 0) {
                    Console.WriteLine($"and " + gifts[j] + ".");
                } else {
                    Console.WriteLine(gifts[j] + ",");
                } // end else
            } // end for 
            Console.WriteLine();
        } // end for 
    } // end method
} // end class