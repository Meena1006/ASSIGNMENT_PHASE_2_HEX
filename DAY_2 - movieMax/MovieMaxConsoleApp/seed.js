// Run once against an empty showtimes collection.
// mongosh "mongodb://localhost:27017" --file seed.js
db = db.getSiblingDB("moviemax_db");

db.showtimes.createIndex({ showId: 1 }, { unique: true });

db.showtimes.insertMany([
  {
    showId: "S101", movieName: "Mission Galaxy", genre: "Action",
    language: "English", ticketPrice: NumberDecimal("250"),
    totalSeats: 100, availableSeats: 65, showTime: "10:00 AM",
    active: true, theatre: { name: "MovieMax Central", screenNumber: 1 },
    facilities: ["Dolby Atmos", "AC"]
  },
  {
    showId: "S102", movieName: "Village Festival", genre: "Comedy",
    language: "Tamil", ticketPrice: NumberDecimal("180"),
    totalSeats: 120, availableSeats: 40, showTime: "01:30 PM",
    active: true, theatre: { name: "MovieMax Central", screenNumber: 2 },
    facilities: ["AC", "Recliner"]
  },
  {
    showId: "S103", movieName: "Beyond Earth", genre: "Science Fiction",
    language: "English", ticketPrice: NumberDecimal("350"),
    totalSeats: 80, availableSeats: 25, showTime: "04:00 PM",
    active: true, theatre: { name: "MovieMax Elite", screenNumber: 1 },
    facilities: ["3D", "Dolby Atmos", "AC"]
  },
  {
    showId: "S104", movieName: "The Hidden Journey", genre: "Thriller",
    language: "Tamil", ticketPrice: NumberDecimal("200"),
    totalSeats: 100, availableSeats: 0, showTime: "06:30 PM",
    active: true, theatre: { name: "MovieMax Elite", screenNumber: 2 },
    facilities: ["AC"]
  },
  {
    showId: "S105", movieName: "Family Reunion", genre: "Drama",
    language: "Hindi", ticketPrice: NumberDecimal("150"),
    totalSeats: 100, availableSeats: 75, showTime: "09:00 AM",
    active: true, theatre: { name: "MovieMax Central", screenNumber: 3 },
    facilities: ["AC"]
  },
  {
    showId: "S106", movieName: "Ocean Adventure", genre: "Adventure",
    language: "English", ticketPrice: NumberDecimal("300"),
    totalSeats: 80, availableSeats: 50, showTime: "09:00 PM",
    active: false, theatre: { name: "MovieMax Elite", screenNumber: 3 },
    facilities: ["3D", "AC"]
  }
]);

print("Number of initial shows:");
print(db.showtimes.countDocuments({}));
printjson(db.showtimes.find().sort({ showId: 1 }).toArray());
