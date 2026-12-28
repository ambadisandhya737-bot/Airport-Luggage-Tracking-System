using System.Text.RegularExpressions;
using AirportAPI.Models;

namespace AirportAPI.Services;

public class LuggageStore
{
    private readonly object _lock = new();
    private readonly List<LuggageItem> _items;

    public LuggageStore()
    {
        _items =
        [
            new LuggageItem
            {
                LuggageId = 101,
                TagNumber = "TAG-101",
                PassengerName = "Rahul Sharma",
                FlightNo = "AI-202",
                SourcePlace = "Bangalore",
                Destination = "Delhi",
                WeightKg = 18.5m,
                Status = "Checked-In",
                Email = "rahul@gmail.com",
                AddedDate = DateTime.Today
            },
            new LuggageItem
            {
                LuggageId = 102,
                TagNumber = "TAG-102",
                PassengerName = "Priya Nair",
                FlightNo = "6E-405",
                SourcePlace = "Mumbai",
                Destination = "Goa",
                WeightKg = 12.0m,
                Status = "In-Transit",
                Email = "priya@gmail.com",
                AddedDate = DateTime.Today
            },
            new LuggageItem
            {
                LuggageId = 103,
                TagNumber = "TAG-103",
                PassengerName = "Arjun Rao",
                FlightNo = "UK-811",
                SourcePlace = "Hyderabad",
                Destination = "Chennai",
                WeightKg = 22.4m,
                Status = "Delivered",
                Email = "arjun@gmail.com",
                AddedDate = DateTime.Today.AddDays(-1)
            }
        ];
    }

    public List<LuggageItem> GetAll(string? status = null, string? search = null)
    {
        lock (_lock)
        {
            IEnumerable<LuggageItem> query = _items;

            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.Status.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    x.LuggageId.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    x.TagNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    x.PassengerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    x.FlightNo.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderBy(x => x.LuggageId).Select(Clone).ToList();
        }
    }

    public LuggageItem? GetById(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(x => x.LuggageId == id);
            return item is null ? null : Clone(item);
        }
    }

    public (bool Ok, string? Error, LuggageItem? Item) Add(LuggageItem input)
    {
        var error = Validate(input, out var normalized);
        if (error is not null) return (false, error, null);

        lock (_lock)
        {
            if (_items.Any(x => x.LuggageId == normalized.LuggageId))
                return (false, $"LuggageId {normalized.LuggageId} already exists.", null);

            _items.Add(normalized);
            return (true, null, Clone(normalized));
        }
    }

    public (bool Ok, bool NotFound, string? Error, LuggageItem? Item) Update(int id, LuggageItem input)
    {
        input.LuggageId = id;
        var error = Validate(input, out var normalized);
        if (error is not null) return (false, false, error, null);

        lock (_lock)
        {
            var existing = _items.FirstOrDefault(x => x.LuggageId == id);
            if (existing is null) return (false, true, "Luggage record not found.", null);

            existing.TagNumber = normalized.TagNumber;
            existing.PassengerName = normalized.PassengerName;
            existing.FlightNo = normalized.FlightNo;
            existing.SourcePlace = normalized.SourcePlace;
            existing.Destination = normalized.Destination;
            existing.WeightKg = normalized.WeightKg;
            existing.Status = normalized.Status;
            existing.Email = normalized.Email;
            existing.AddedDate = normalized.AddedDate;

            return (true, false, null, Clone(existing));
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = _items.FirstOrDefault(x => x.LuggageId == id);
            if (existing is null) return false;
            return _items.Remove(existing);
        }
    }

    private static string? Validate(LuggageItem input, out LuggageItem normalized)
    {
        normalized = new LuggageItem();

        if (input.LuggageId <= 0)
            return "LuggageId must be a positive number.";

        var tag = (input.TagNumber ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(tag, @"^TAG-\d{3}$"))
            return "TagNumber must match TAG-101 format.";

        var name = (input.PassengerName ?? string.Empty).Trim();
        if (!Regex.IsMatch(name, @"^[a-zA-Z ]{3,30}$"))
            return "PassengerName must contain only alphabets (3-30 characters).";

        var flight = (input.FlightNo ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(flight, @"^(AI|6E|UK|SG)-\d{3}$"))
            return "FlightNo must match AI-202, 6E-405, UK-811, or SG-101 format.";

        var source = LuggageRules.Cities.FirstOrDefault(
            c => c.Equals((input.SourcePlace ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));
        if (source is null)
            return $"SourcePlace must be one of: {string.Join(", ", LuggageRules.Cities)}.";

        var destination = LuggageRules.Cities.FirstOrDefault(
            c => c.Equals((input.Destination ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));
        if (destination is null)
            return $"Destination must be one of: {string.Join(", ", LuggageRules.Cities)}.";

        if (source.Equals(destination, StringComparison.OrdinalIgnoreCase))
            return "Destination cannot be the same as SourcePlace.";

        if (input.WeightKg <= 0 || input.WeightKg > 50)
            return "WeightKg must be between 0.1 and 50.";

        var status = LuggageRules.Statuses.FirstOrDefault(
            s => s.Equals((input.Status ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));
        if (status is null)
            return $"Status must be one of: {string.Join(", ", LuggageRules.Statuses)}.";

        var email = (input.Email ?? string.Empty).Trim();
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return "Email must be in a valid format like abc@gmail.com.";

        if (input.AddedDate == default)
            return "AddedDate must be a valid date.";

        normalized = new LuggageItem
        {
            LuggageId = input.LuggageId,
            TagNumber = tag,
            PassengerName = name,
            FlightNo = flight,
            SourcePlace = source,
            Destination = destination,
            WeightKg = input.WeightKg,
            Status = status,
            Email = email,
            AddedDate = input.AddedDate.Date
        };

        return null;
    }

    private static LuggageItem Clone(LuggageItem x) => new()
    {
        LuggageId = x.LuggageId,
        TagNumber = x.TagNumber,
        PassengerName = x.PassengerName,
        FlightNo = x.FlightNo,
        SourcePlace = x.SourcePlace,
        Destination = x.Destination,
        WeightKg = x.WeightKg,
        Status = x.Status,
        Email = x.Email,
        AddedDate = x.AddedDate
    };
}
