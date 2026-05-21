using System;

class Date
{
    // Attributes
    private int day, month, year;
    private bool invalid = false;

    // Default constructor
    public Date() { }

    // Value constructor
    public Date(int month, int day, int year)
    {
        this.month = DateChecker(month, "month");
        this.day = DateChecker(day, "day");
        this.year = DateChecker(year, "year");
    }

    // Display methods
    public string DisplayUSFormat()
    {
        if (!invalid)
            return ($"{month:D2}/{day:D2}/{year}"); // Date in US format
        else
            return ("Invalid date");
    }

    public string DisplayIntlFormat()
    {
        if (!invalid)
            return ($"{year}-{month:D2}-{day:D2}"); // Date in international format
        else
            return ("Invalid date");
    }


    // Properties
    public int Month
    {
        get { return this.month; }
        set { this.month = DateChecker(value, "month"); }
    }

    public int Day
    {
        get { return this.day; }
        set { this.day = DateChecker(value, "day"); }
    }

    public int Year
    {
        get { return this.year; }
        set { this.year = DateChecker(value, "year"); }
    }

    // Method to check if an inputted value is valid
    private int DateChecker(int value, string type)
    {
        switch (type)
        {
            case "month": // check if the value is a valid month
                if (value >= 1 && value <= 12)
                    return value;
                else
                {
                    Console.WriteLine("Invalid month"); // notify the user the month is invalid
                    invalid = true; // make the date invalid
                    return 0;
                }
            case "day": // check if the value is a valid day
                if (value >= 1 && value <= 31)
                    return value;
                else
                {
                    Console.WriteLine("Invalid day"); // notify the user the day is invalid
                    invalid = true; // make the date invalid
                    return 0;
                }
            case "year": // check if the value is a valid year
                if (value >= 1000 && value <= 9999)
                    return value;
                else
                {
                    Console.WriteLine("Year must be 4 digits"); // notify the user the year is invalid
                    invalid = true; // make the date invalid
                    return 0;
                }
            default:
                return 0;
        }
    }

    public static bool operator ==(Date date1, Date date2)
    {
        if (date1.Year != date2.Year) // Check if the years are equal
            return false;

        if (date1.Month != date2.Month) // Check if the months are equal
            return false;

        if (date1.Day != date2.Day) // Check if the days are equal
            return false;

        return true; // Return true if nothing is unequal
    }

    public static bool operator !=(Date date1, Date date2)
    {
        if (date1.invalid || date2.invalid) // Return false if either dates are invalid
            return false;

        return !(date1 == date2); // Return the inverted result of the '==' operator
    }

    public static bool operator <(Date date1, Date date2)
    {
        if (date1.invalid || date2.invalid) // Return false if either dates are invalid
            return false;

        if (date1.year < date2.Year) // Check if date1's year is lower than date2's
            return true;
        else if (date1.Year > date2.Year)
            return false;

        if (date1.Month < date2.Month) // Check if date1's month is lower than date2's
            return true;
        else if (date1.Month > date2.Month)
            return false;

        return date1.Day < date2.Day; // Return if date1's day is lower than date2's
    }

    public static bool operator >(Date date1, Date date2)
    {
        if (date1.invalid || date2.invalid) // Return false if either dates are invalid
            return false;

        return !(date1 < date2); // Call the '<' operator and invert the result
    }

    public static bool operator <=(Date date1, Date date2)
    {
        if (date1.invalid || date2.invalid) // Return false if either dates are invalid
            return false;

        return (date1 < date2 || date1 == date2); // Call the '<' and '==' operators
    }

    public static bool operator >=(Date date1, Date date2)
    {
        if (date1.invalid || date2.invalid) // Return false if either dates are invalid
            return false;

        return (date1 > date2 || date1 == date2);
    }

    public override bool Equals(object o)
    {
        return false;
    }

    public override int GetHashCode()
    {
        return 1;
    }
}