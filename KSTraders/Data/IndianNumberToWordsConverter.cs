
    using System;
    using System.Text;

    namespace KSTraders.Helpers
    {
        public static class IndianNumberToWordsConverter
        {
            public static string ConvertAmountToWords(decimal amount)
            {
                if (amount == 0)
                    return "Zero Rupees Only";

                var intPart = (long)Math.Floor(amount);
                var fractionPart = (int)((amount - intPart) * 100);

                var words = NumberToWords(intPart) + " Rupees";
                if (fractionPart > 0)
                    words += " and " + NumberToWords(fractionPart) + " Paise";

                return words + " Only";
            }

            private static string NumberToWords(long number)
            {
                if (number == 0)
                    return "zero";

                if (number < 0)
                    return "minus " + NumberToWords(Math.Abs(number));

                string[] unitsMap = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
                                  "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen",
                                  "eighteen", "nineteen" };
                string[] tensMap = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

                var words = new StringBuilder();

                if ((number / 10000000) > 0)
                {
                    words.Append(NumberToWords(number / 10000000) + " crore ");
                    number %= 10000000;
                }

                if ((number / 100000) > 0)
                {
                    words.Append(NumberToWords(number / 100000) + " lakh ");
                    number %= 100000;
                }

                if ((number / 1000) > 0)
                {
                    words.Append(NumberToWords(number / 1000) + " thousand ");
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words.Append(NumberToWords(number / 100) + " hundred ");
                    number %= 100;
                }

                if (number > 0)
                {
                    if (words.Length != 0)
                        words.Append("and ");

                    if (number < 20)
                        words.Append(unitsMap[number]);
                    else
                    {
                        words.Append(tensMap[number / 10]);
                        if ((number % 10) > 0)
                            words.Append("-" + unitsMap[number % 10]);
                    }
                }

                return words.ToString().Trim();
            }
        }
    }

