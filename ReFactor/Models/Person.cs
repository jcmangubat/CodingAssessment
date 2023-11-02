using System;

namespace ReFactor.Models
{
    /// <summary>
    /// Renamed the People class to Person to follow the singular naming convention 
    /// for individual entities. Also, contained in this separate file as best practice 
    /// allowing multiple developers work on the same area simultaneously.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Updated the Under16 variable to use DateTime instead of DateTimeOffset for consistency and simplicity.
        /// </summary>
        private static readonly DateTime Under16 = DateTime.UtcNow.AddYears(-15);

        public string Name { get; private set; }

        /// <summary>
        /// Refactored to use DateTime this time for reason same as the Under16.
        /// Also, renamed explicitly from DOB to add clarity.
        /// </summary>
        public DateTime DateOfBirth { get; private set; }

        /// <summary>
        /// Came out as a habit - while probably just superficial practice for others, I choose to 
        /// regionalized into block for these constructors as personalized best practice for past experiences 
        /// where a class could grow based on new or added requirements.
        /// </summary>
        /// <param name="name"></param>
        /// 
        #region constructors

        public Person(string name)
            : this(name, Under16)
        {
        }

        public Person(string name, DateTime dateOfBirth)
        {
            Name = name;
            DateOfBirth = dateOfBirth;
        }

        #endregion
    }
}