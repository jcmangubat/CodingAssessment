using System;
using System.Collections.Generic;
using System.Linq;

namespace CodingAssessment.Refactor
{
    // Code review comments:
    // 
    //  1. This file should be broken down into its significant use or purpose with its name the same as its filename.
    //  2. Fusing multiple classes into just one file creates problems later on when multiple developers are
    //      working on the area these classes are intended for.
    //  3. People class name is plural while the object is intended for singular entity.

    public class People
    {
        private static readonly DateTimeOffset Under16 = DateTimeOffset.UtcNow.AddYears(-15); 
            // <-- DateTimeOffset can be changed into DateTime for consistency and simplicity. However,
            // is this field to later project use in a time-zone sensitive business requirement?

        public string Name { get; private set; }
        
        public DateTimeOffset DOB { get; private set; } // <- Datatype used for this property is expressed the same as above.
                                                        // Moreover, DOB can be renamed into a more meaningful field name. 
                                                        // Abbreviated fields should be used with caution as this may later add noise to technical or
                                                        // functional documentations adding confusion among readers. 

        public People(string name) : this(name, Under16.Date)
        {
        }

        public People(string name, DateTime dob)
        {
            Name = name;
            DOB = dob;
        }
    }

    public class BirthingUnit
    {
        /// <summary>
        /// MaxItemsToRetrieve                          // <-- This is a misleading comment and could get other developers confused.
        /// </summary>
        private List<People> _people;                   // <-- While this private property has been assigned from the constructor, it was
                                                        // never reassigned anywhere in the class. Therefore, 'readonly' modifer can be added.
                                                        // <-- This variable is never used anywhere or outside the class

        public BirthingUnit()
        {
            _people = new List<People>();
        }

        /// <summary>
        /// GetPeoples                                  // <-- This is a misleading comment and could get other developers confused.
        /// </summary>
        /// <param name="j"></param>
        /// <returns>List<object></returns>
        public List<People> GetPeople(int i)            // <-- meaningful parameter names should always be observed.
        {
            for (int j = 0; j < i; j++)                 
            {
                try
                {
                    // Creates a dandon Name            // <-- mispelled word in comment.
                    string name = string.Empty;
                    var random = new Random();          // <-- The usage of a Random object inside this loop to generate random names could lead to inefficiencies,
                                                        //      especially when creating multiple instances of this class.
                    if (random.Next(0, 1) == 0) {
                        name = "Bob";
                    }
                    else {
                        name = "Betty";
                    }                                   // <-- These lines obtaining the name value can be contained in a
                                                        //      private function to simplify the iteration block.
                    // Adds new people to the list
                    _people.Add(new People(name, DateTime.UtcNow.Subtract(new TimeSpan(random.Next(18, 85) * 356, 0, 0, 0))));
                                                        // <-- This line should be broken into each of when the value of the parameter
                                                        //      is created for the purpose of easing the debugging and later maintainability.
                }
                catch (Exception e)
                {
                    // Dont think this should ever happen   // <-- comment is unnecessary and may mislead other developers
                    throw new Exception("Something failed in user creation");
                                                        // <-- If exception is indeed thrown, this line throws a generic exception without handling or
                                                        //      providing meaningful information about the error. 
                }
            }
            return _people;                             // <-- This function is directly affecting the privately declared variable called '_people',
                                                        //      This can be improved by not returning a list at all but instead, introduce a property
                                                        //      of People with setter and getter of this same variable.
        }

        private IEnumerable<People> GetBobs(bool olderThan30)   // <-- Should this function be made public? This function can be expressed as labda
                                                                // given code inside is one liner coalesce of a value. Also, The if-else block inside this method could
                                                                // be simplified as it performs similar operations in both cases, leading to redundant code.
        {
            return olderThan30 ? _people.Where(x => x.Name == "Bob" && x.DOB >= DateTime.Now.Subtract(new TimeSpan(30 * 356, 0, 0, 0))) : _people.Where(x => x.Name == "Bob");
        }

        public string GetMarried(People p, string lastName) // <-- Parameter name wrongly worded.
        {
            if (lastName.Contains("test"))
                return p.Name;                              // <-- Potential exception thrown given p of People could be null.
            if ((p.Name.Length + lastName).Length > 255)    // <-- The string length check in the GetMarried method does not effectively truncate the string
                                                            //      if it exceeds the limit. 
            {
                (p.Name + " " + lastName).Substring(0, 255);    // <-- The substring operation does not assign the result to any variable.
            }

            return p.Name + " " + lastName;
        }
    }
}