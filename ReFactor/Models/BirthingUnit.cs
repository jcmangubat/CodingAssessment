using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ReFactor.Models
{
    /// <summary>
    /// Contained in this separate file as best practice 
    /// allowing multiple developers work on the same area simultaneously.
    /// </summary>
    public class BirthingUnit
    {
        public List<Person> People { get; private set; } = new();

        #region public method members

        /// <summary>
        /// Renamed previously declared parameter 'i' into more 
        /// descriptive 'count' for clarity of use.
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<Person> GetPeople(int count)
        {
            for (int j = 0; j < count; j++)
            {
                try
                {
                    // refactored because,
                    // 1. long repetitive codes converted into reusable and re-executable methods
                    // 2. converted implicitly declared variables into vars as best practice as
                    //      mentioned in C# Coding Guidelines pertaining to code consistency.
                    var name = GenerateRandomName();
                    var dob = GenerateRandomDateOfBirth();
                    var person = new Person(name, dob);
                    People.Add(person);
                }
                catch (Exception e)
                {
                    // refactored because,
                    //  exceptions need to be descriptive and exact - not vague.
                    //  provides more context for potential errors.
                    throw new Exception("Failed to create a new user", e);
                }
            }
            return People;
        }

        /// <summary>
        /// Made public as I've identified this to be a testable 
        /// method member of this class. Also, expressed the function as lambda to 
        /// make this syntatically light.
        /// </summary>
        /// <param name="olderThan30"></param>
        /// <returns></returns>
        public IEnumerable<Person> GetBobs(bool olderThan30) =>
            People.Where(x => x.Name == "Bob" && (!olderThan30 || x.DateOfBirth <= DateTime.Now.AddYears(-30)));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="person"></param>
        /// <param name="lastName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string GetMarried(Person person, string lastName)
        {
            if (person == null)
                throw new Exception("Person cannot be null");

            // Extracted the condition for checking if the last name
            // contains "test" into a separate method IsTestLastName
            // for clarity, improve readability and allows condition expandable
            // in case there are changes in a requirement for this particular
            // method member.
            if (IsTestLastName(lastName))
                return person.Name;

            // made sure the truncated variables does not trail or heads black characters
            var fullName = $"{person.Name} {lastName}".Trim();

            // Refactored for the same reason as IsTestLastName's.
            // Moreover, this removed the unnecessary conditional block that was
            // not returning anything, and allow handling of the truncation logic based on the
            // length of the full name, thereby improving the maintainability of the
            // code and making it easier to understand the purpose of the method.
            return TruncateFullName(fullName);
        }

        #endregion

        #region private members

        private static string GenerateRandomName() =>
            new Random().Next(2) == 0 ? "Bob" : "Betty";

        private static DateTime GenerateRandomDateOfBirth()
        {
            var random = new Random();
            var ageInYears = random.Next(18, 85);
            return DateTime.UtcNow.AddYears(-ageInYears);
        }

        private static bool IsTestLastName(string lastName) =>
            lastName.Contains("test");

        private static string TruncateFullName(string fullName) =>
            fullName.Length > 255 ? fullName[..255] : fullName;

        #endregion
    }
}