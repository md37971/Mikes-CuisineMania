namespace RestaurantProjectBalzor {
    public static class CustomerStorage {
        public static List<CustomerReservation> customers { get; set; } = getSampleData();

        //A method that creates a static list of customer sample data and returns it.
        public static List<CustomerReservation> getSampleData() {
            List<CustomerReservation> list = new();
            CustomerReservation obj1 = new CustomerReservation("Tim", "Johnson", "exampleMail@example.com", "555-0100", 4653, 3, "");
            CustomerReservation obj2 = new CustomerReservation("Michael", "Delgado", "exampleMail@example.com", "555-0101", 3424, 5, "May need additional chairs for a bigger party.");
            CustomerReservation obj3 = new CustomerReservation("John", "Doe", "exampleMail@example.com", "555-0102", 2457, 1, "One person in our reservation has a peanut allergy.");

            list.Add(obj1);
            list.Add(obj2);
            list.Add(obj3);

            return list;
        }
    }

    //Class of all required customer reservation fields.
    public class CustomerReservation {
        static Random rand = new Random();

        public static int reservationCount;
        public string firstName { get; set; }

        public string lastName { get; set; }

        public string email { get; set; }

        public string phoneNumber { get; set; }

        public int reservationID { get; set; }

        public DateOnly reservationDate { get; set; }

        public TimeOnly reservationTime { get; set; }

        public int numOfGuests { get; set; }

        public string additonalNotes { get; set; }

        public int itemPosition { get; set; }

        public double reservationCost { get; set; }

        //Constructor for sample data of customer reservation.
        public CustomerReservation(string firstName, string lastName, string email, string phoneNumber, int reservationID, DateOnly reservationDate,
            TimeOnly reservationTime, int numOfGuests, string additionalNotes) {
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.reservationID = reservationID;
            this.reservationDate = reservationDate;
            this.reservationTime = reservationTime;
            this.numOfGuests = numOfGuests;
            this.additonalNotes = additionalNotes;
            this.itemPosition = reservationCount;
            reservationCount++;
        }

        //Constructor for when a user creates a customer reservation.
        public CustomerReservation(string firstName, string lastName, string email, string phoneNumber, int reservationID, int numOfGuests, string additionalNotes) {
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.reservationID = reservationID;
            this.reservationDate = createFakeDate();
            this.reservationTime = createFakeTime();
            this.numOfGuests = numOfGuests;
            this.additonalNotes = additionalNotes;
            this.itemPosition = reservationCount;
            reservationCount++;
        }

        //Calculate Reservation cost based on number of attendance and tax.
        public string calcReserverationCost(int numOfGuests) {
            double cost = 0;
            string convertPriceToString = "";
            //12 per person  + tax | 10% tax.

            cost = (12 * numOfGuests) + (12 * numOfGuests * 0.1);
            convertPriceToString = $"{cost:C2}";

            return convertPriceToString;
        }

        //Combine first and last names.
        public string combineNames() {
            return firstName + " " + lastName;
        }
        
        //For sample reservation, create a fake time that's correlates with the restaurants opening times.
        public TimeOnly createFakeTime() {
            string[] minSlot = { "00", "15", "30", "45" };
            int randHour = rand.Next(7,20); // 7AM - 8PM
            TimeOnly fakeTime = TimeOnly.Parse($"{randHour}:{minSlot[rand.Next(0,minSlot.Length)]}");

            return fakeTime;
        }

        //For sample reservations, create a fake date that correlates with the restaurants opening dates. (Avoids Sunday for closing)
        public DateOnly createFakeDate() {
           this.reservationDate = DateOnly.FromDateTime( DateTime.Now );

            this.reservationDate = this.reservationDate.AddDays(rand.Next(1,10));

            if (this.reservationDate.DayOfWeek == DayOfWeek.Sunday) {
                createFakeDate();
            }

            return this.reservationDate;
        }
    }

    public class NavigationObjectState {

        //Used to pass an object's navigation state to navigate to a customer reservation.
        public CustomerReservation CustomerReservation { get; set; }
    }
}
