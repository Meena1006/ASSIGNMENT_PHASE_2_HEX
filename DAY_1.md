##  Section A – Database creation and insertion

**1. Create database and collection**


show dbs

use hex_fleetgo_rental

db.createCollection("vehicles")

show collections


**2. Insert V101 – Single document**

db.vehicles.insertOne({
    vehicleId: "V101",
    name: "Swift",
    category: "Hatchback",
    dailyRate: 1400,
    availableUnits: 6,
    active: true,
    branch: {
        code: "CHN-01",
        city: "Chennai"
    },
    specifications: {
        seats: 5,
        fuel: "Petrol",
        transmission: "Manual"
    },
    tags: ["budget", "city"],
    pickupSlots: [
        { shift: "Morning", units: 4 },
        { shift: "Evening", units: 2 }
    ],
    insuranceIncluded: true,
    createdAt: new Date("2026-12-01T00:00:00Z")
})


**3. Insert V102 to V110 – Multiple documents**

db.vehicles.insertMany([
    {
        vehicleId: "V102",
        name: "Baleno",
        category: "Hatchback",
        dailyRate: 1600,
        availableUnits: 4,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: {
            seats: 5,
            fuel: "Petrol",
            transmission: "Automatic"
        },
        tags: ["budget", "city"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 4 }
        ],
        insuranceIncluded: true,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V103",
        name: "City",
        category: "Sedan",
        dailyRate: 2200,
        availableUnits: 3,
        active: true,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: {
            seats: 5,
            fuel: "Petrol",
            transmission: "Manual"
        },
        tags: ["business", "city"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 1 }
        ],
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V104",
        name: "Verna",
        category: "Sedan",
        dailyRate: 2400,
        availableUnits: 0,
        active: false,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: {
            seats: 5,
            fuel: "Petrol",
            transmission: "Automatic"
        },
        tags: ["business", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 0 }
        ],
        insuranceIncluded: false,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V105",
        name: "Creta",
        category: "SUV",
        dailyRate: 2800,
        availableUnits: 5,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: {
            seats: 5,
            fuel: "Diesel",
            transmission: "Automatic"
        },
        tags: ["family", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 3 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V106",
        name: "Seltos",
        category: "SUV",
        dailyRate: 2800,
        availableUnits: 2,
        active: true,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: {
            seats: 5,
            fuel: "Diesel",
            transmission: "Manual"
        },
        tags: ["family", "business"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V107",
        name: "Innova",
        category: "Van",
        dailyRate: 3800,
        availableUnits: 4,
        active: true,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: {
            seats: 7,
            fuel: "Diesel",
            transmission: "Automatic"
        },
        tags: ["family", "airport"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 2 }
        ],
        insuranceIncluded: true,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V108",
        name: "Ertiga",
        category: "Van",
        dailyRate: 2600,
        availableUnits: 1,
        active: true,
        branch: { code: "CBE-01", city: "Coimbatore" },
        specifications: {
            seats: 7,
            fuel: "Petrol",
            transmission: "Manual"
        },
        tags: ["family", "budget"],
        pickupSlots: [
            { shift: "Morning", units: 1 },
            { shift: "Evening", units: 0 }
        ],
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V109",
        name: "Nexon EV",
        category: "SUV",
        dailyRate: 3000,
        availableUnits: 3,
        active: true,
        branch: { code: "BLR-01", city: "Bengaluru" },
        specifications: {
            seats: 5,
            fuel: "Electric",
            transmission: "Automatic"
        },
        tags: ["eco", "premium"],
        pickupSlots: [
            { shift: "Morning", units: 2 },
            { shift: "Evening", units: 1 }
        ],
        insuranceIncluded: true,
        createdAt: new Date("2026-12-01T00:00:00Z")
    },
    {
        vehicleId: "V110",
        name: "Tiago EV",
        category: "Hatchback",
        dailyRate: 1800,
        availableUnits: 0,
        active: false,
        branch: { code: "CHN-01", city: "Chennai" },
        specifications: {
            seats: 5,
            fuel: "Electric",
            transmission: "Automatic"
        },
        tags: ["eco", "budget"],
        pickupSlots: [
            { shift: "Morning", units: 0 },
            { shift: "Evening", units: 0 }
        ],
        createdAt: new Date("2026-12-01T00:00:00Z")
    }
])


**4. Display all documents, count and retrieve V105**


db.vehicles.find()

db.vehicles.countDocuments()

db.vehicles.findOne({ vehicleId: "V105" })


## Section B – CRUD read operations and filters

**5. Find SUV vehicles and non-SUV vehicles**


// SUV vehicles
db.vehicles.find({
    category: "SUV"
})

// Vehicles other than SUV
db.vehicles.find({
    category: { $ne: "SUV" }
})


**6. Find vehicles based on daily rate**

// Daily rate greater than 2400
db.vehicles.find({
    dailyRate: { $gt: 2400 }
})

// Daily rate greater than or equal to 2800
db.vehicles.find({
    dailyRate: { $gte: 2800 }
})


**7. Find vehicles based on available units**

// Fewer than 3 available units
db.vehicles.find({
    availableUnits: { $lt: 3 }
})

// At most 1 available unit
db.vehicles.find({
    availableUnits: { $lte: 1 }
})


**8. Daily rate between 1600 and 2800 (inclusive)**

db.vehicles.find({
    dailyRate: {
        $gte: 1600,
        $lte: 2800
    }
})

**9. Find Hatchback or Sedan vehicles using $in and $nin**

// Hatchback or Sedan
db.vehicles.find({
    category: {
        $in: ["Hatchback", "Sedan"]
    }
})

// Vehicles outside both categories
db.vehicles.find({
    category: {
        $nin: ["Hatchback", "Sedan"]
    }
})

**10. Find active vehicles with rate not exceeding 2800 and at least 2 units**


db.vehicles.find({
    $and: [
        { active: true },
        { dailyRate: { $lte: 2800 } },
        { availableUnits: { $gte: 2 } }
    ]
})


**11. Find inactive vehicles OR vehicles with daily rate below 1500**


db.vehicles.find({
    $or: [
        { active: false },
        { dailyRate: { $lt: 1500 } }
    ]
})


**12. Find names starting with S and ending with EV**


// Names starting with S (case-insensitive)
db.vehicles.find({
    name: { $regex: "^s", $options: "i" }
})

// Names ending with EV
db.vehicles.find({
    name: { $regex: "EV$", $options: "i" }
})


**13. Check whether insuranceIncluded exists or is absent**

// Insurance field exists
db.vehicles.find({
    insuranceIncluded: { $exists: true }
})

// Insurance field is absent
db.vehicles.find({
    insuranceIncluded: { $exists: false }
})

// Insurance explicitly has false value
db.vehicles.find({
    insuranceIncluded: false
})



## Section C – Embedding and arrays

**14. Find vehicles offered by Chennai branch**

db.vehicles.find(
    { "branch.city": "Chennai" },
    {
        _id: 0,
        vehicleId: 1,
        name: 1,
        branch: 1
    }
)

**15. Find vehicles with at least 7 seats and Automatic transmission**

db.vehicles.find({
    "specifications.seats": { $gte: 7 },
    "specifications.transmission": "Automatic"
})

**16. Find Electric vehicles with at least one available unit and sort by rate ascending**


db.vehicles.find({
    "specifications.fuel": "Electric",
    availableUnits: { $gte: 1 }
}).sort({
    dailyRate: 1
})

**17. Find vehicles with family tag and both family and premium tags**


// Vehicles containing family tag
db.vehicles.find({
    tags: "family"
})


db.vehicles.find({
    tags: {
        $all: ["family", "premium"]
    }
})


**18. Find vehicles containing at least one of eco, budget or airport tags**


db.vehicles.find({
    tags: {
        $in: ["eco", "budget", "airport"]
    }
})


**19. Find vehicles with Morning pickup slot having at least one unit**

db.vehicles.find({
    pickupSlots: {
        $elemMatch: {
            shift: "Morning",
            units: { $gte: 1 }
        }
    }
})


**20. Find vehicles with Evening pickup slot having at least two units**


db.vehicles.find({
    pickupSlots: {
        $elemMatch: {
            shift: "Evening",
            units: { $gte: 2 }
        }
    }
})



## Section D – Projection, sorting and pagination

**21. Display only vehicleId, name and dailyRate for active vehicles**


db.vehicles.find(
    { active: true },
    {
        _id: 0,
        vehicleId: 1,
        name: 1,
        dailyRate: 1
    }
)

**22. Display all fields except tags and pickupSlots**

db.vehicles.find(
    {},
    {
        tags: 0,
        pickupSlots: 0
    }
)

**23. Display name, branch.city and specifications.seats for vehicles with at least 3 units**

db.vehicles.find(
    { availableUnits: { $gte: 3 } },
    {
        _id: 0,
        name: 1,
        "branch.city": 1,
        "specifications.seats": 1
    }
)


**24. Display active vehicles in descending daily-rate order**


db.vehicles.find({
    active: true
}).sort({
    dailyRate: -1,
    vehicleId: 1
})


**25. Find the three cheapest currently rentable vehicles**


db.vehicles.find(
    {
        active: true,
        availableUnits: { $gt: 0 }
    },
    {
        _id: 0,
        vehicleId: 1,
        name: 1,
        dailyRate: 1,
        availableUnits: 1
    }
).sort({
    dailyRate: 1,
    vehicleId: 1
}).limit(3)


**26. Implement pagination with page size 3**

// Page 1
db.vehicles.find({
    active: true
}).sort({
    dailyRate: 1,
    vehicleId: 1
}).skip(0).limit(3)


// Page 2
db.vehicles.find({
    active: true
}).sort({
    dailyRate: 1,
    vehicleId: 1
}).skip(3).limit(3)

**Explanation:**

- `skip(0)` skips no documents for page 1.
- `skip(3)` skips the first three documents for page 2.
- `limit(3)` returns a maximum of three documents per page.
- Sorting by vehicleId after dailyRate provides a deterministic order.

## Section E – Update, replacement and upsert

**27. Update dailyRate and nested transmission**


// Before update
db.vehicles.findOne({ vehicleId: "V103" })

// Change dailyRate to 2350
db.vehicles.updateOne(
    { vehicleId: "V103" },
    {
        $set: { dailyRate: 2350 }
    }
)

// Verify after update
db.vehicles.findOne({ vehicleId: "V103" })


// Before update
db.vehicles.findOne({ vehicleId: "V105" })

// Change nested transmission to Manual
db.vehicles.updateOne(
    { vehicleId: "V105" },
    {
        $set: {
            "specifications.transmission": "Manual"
        }
    }
)

// Verify after update
db.vehicles.findOne({ vehicleId: "V105" })


**28. Deactivate and reactivate all Coimbatore vehicles**

// Before update
db.vehicles.find({
    "branch.city": "Coimbatore"
})

// Deactivate Coimbatore vehicles
db.vehicles.updateMany(
    { "branch.city": "Coimbatore" },
    {
        $set: { active: false }
    }
)

// Verify deactivation
db.vehicles.find({
    "branch.city": "Coimbatore",
    active: false
})

// Reactivate Coimbatore vehicles
db.vehicles.updateMany(
    { "branch.city": "Coimbatore" },
    {
        $set: { active: true }
    }
)

// Verify reactivation
db.vehicles.find({
    "branch.city": "Coimbatore",
    active: true
})


**29. Increase and decrease availableUnits**


// Before update
db.vehicles.findOne({ vehicleId: "V101" })

// Increase available units by 2
db.vehicles.updateOne(
    { vehicleId: "V101" },
    {
        $inc: { availableUnits: 2 }
    }
)

// Verify
db.vehicles.findOne({ vehicleId: "V101" })

// Decrease available units by 1 only if count is at least 1
db.vehicles.updateOne(
    {
        vehicleId: "V101",
        availableUnits: { $gte: 1 }
    },
    {
        $inc: { availableUnits: -1 }
    }
)

// Verify after decrement
db.vehicles.findOne({ vehicleId: "V101" })

**30. Add and remove tags and remove insurance field**


// Before update
db.vehicles.findOne({ vehicleId: "V107" })

// Add weekend tag
db.vehicles.updateOne(
    { vehicleId: "V107" },
    {
        $push: { tags: "weekend" }
    }
)

// Verify
db.vehicles.findOne({ vehicleId: "V107" })


// Before update
db.vehicles.findOne({ vehicleId: "V108" })

// Remove budget tag
db.vehicles.updateOne(
    { vehicleId: "V108" },
    {
        $pull: { tags: "budget" }
    }
)

// Verify
db.vehicles.findOne({ vehicleId: "V108" })


// Before update
db.vehicles.findOne({ vehicleId: "V104" })

// Remove insuranceIncluded field
db.vehicles.updateOne(
    { vehicleId: "V104" },
    {
        $unset: { insuranceIncluded: "" }
    }
)

// Verify
db.vehicles.findOne({ vehicleId: "V104" })


**31. Replace the entire V110 document**

// Before replacement
db.vehicles.findOne({ vehicleId: "V110" })

// Replace entire document
db.vehicles.replaceOne(
    { vehicleId: "V110" },
    {
        vehicleId: "V110",
        name: "Tiago EV Plus",
        category: "Hatchback",
        dailyRate: 1950,
        availableUnits: 2,
        active: true,
        branch: {
            code: "CHN-01",
            city: "Chennai"
        },
        specifications: {
            seats: 5,
            fuel: "Electric",
            transmission: "Automatic"
        },
        tags: ["eco", "city"],
        pickupSlots: [
            { shift: "Morning", units: 1 },
            { shift: "Evening", units: 1 }
        ],
        createdAt: new Date("2026-12-01T00:00:00Z")
    }
)

// Verify after replacement
db.vehicles.findOne({ vehicleId: "V110" })
=

**Note:** `replaceOne()` replaces the document's fields. Since `_id` is omitted from the replacement document, MongoDB preserves the existing `_id`. The insuranceIncluded field is also omitted as required.

**32. Upsert a new vehicle V111**

// First upsert - Insert V111 if it does not exist
db.vehicles.updateOne(
    { vehicleId: "V111" },
    {
        $setOnInsert: {
            vehicleId: "V111",
            name: "Aura",
            category: "Sedan",
            availableUnits: 2,
            active: true,
            branch: {
                code: "CBE-01",
                city: "Coimbatore"
            },
            specifications: {
                seats: 5,
                fuel: "Petrol",
                transmission: "Manual"
            },
            tags: ["budget", "city"],
            pickupSlots: [
                { shift: "Morning", units: 1 },
                { shift: "Evening", units: 1 }
            ],
            insuranceIncluded: true,
            createdAt: new Date()
        },
        $set: {
            dailyRate: 1900
        }
    },
    { upsert: true }
)

// Verify V111
db.vehicles.findOne({ vehicleId: "V111" })


// Second upsert - Change dailyRate to 2000
db.vehicles.updateOne(
    { vehicleId: "V111" },
    {
        $set: {
            dailyRate: 2000
        }
    },
    { upsert: true }
)

// Verify V111
db.vehicles.findOne({ vehicleId: "V111" })

// Check duplicate records
db.vehicles.countDocuments({
    vehicleId: "V111"
})


**Explanation:**

- `upsert: true` inserts a document if no matching document exists.
- `$setOnInsert` sets fields only when a new document is inserted.
- `$set` updates the dailyRate to 2000.
- The original `createdAt` remains unchanged because the second operation does not modify it.
- The final count of V111 should be 1.

## Section F – Deletion and evidence

**33. Delete discontinued vehicle V104**

// Preview before deletion
db.vehicles.find({
    vehicleId: "V104"
})

// Delete V104
db.vehicles.deleteOne({
    vehicleId: "V104"
})

// Verify deletion
db.vehicles.find({
    vehicleId: "V104"
})

// Check count
db.vehicles.countDocuments({
    vehicleId: "V104"
})


34. Delete V102 and V106 using $in

// Preview both records before deletion
db.vehicles.find({
    vehicleId: {
        $in: ["V102", "V106"]
    }
})

// Delete both records
db.vehicles.deleteMany({
    vehicleId: {
        $in: ["V102", "V106"]
    }
})

// Verify deletion
db.vehicles.find({
    vehicleId: {
        $in: ["V102", "V106"]
    }
})

// Verify count
db.vehicles.countDocuments({
    vehicleId: {
        $in: ["V102", "V106"]
    }
})


35. Final document count and verification

// Final document count
db.vehicles.countDocuments()

// Verify updated V101
db.vehicles.findOne({
    vehicleId: "V101"
})

// Verify updated V103
db.vehicles.findOne({
    vehicleId: "V103"
})

// Verify updated V105
db.vehicles.findOne({
    vehicleId: "V105"
})

// Verify updated V107
db.vehicles.findOne({
    vehicleId: "V107"
})

// Verify updated V108
db.vehicles.findOne({
    vehicleId: "V108"
})

// Verify updated V110
db.vehicles.findOne({
    vehicleId: "V110"
})

// Verify updated V111
db.vehicles.findOne({
    vehicleId: "V111"
})

// Display all remaining documents
db.vehicles.find().sort({
    vehicleId: 1
})


