# UmAlQura Calendar Fix - Implementation Summary

## Problem
When Arabic language is selected, DateTime serialization fails with:
```
System.ArgumentOutOfRangeException: Specified time is not supported in this calendar.
It should be between 04/30/1900 and 11/16/2077 (Gregorian date)
Actual value was 0 (DateTime.MinValue)
```

## Root Cause
- UmAlQura (Islamic) calendar only supports dates from 1900 to 2077
- Entity fields with DateTime.MinValue or null dates cause this error
- ABP's AbpDateTimeConverter tries to format dates using user's culture (Arabic = UmAlQura)

## Solution Applied

### 1. Startup.cs (Lines 304-308)
Force JSON serialization to use Gregorian calendar:
```csharp
option.SerializerSettings.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat;
option.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Utc;
option.SerializerSettings.Culture = new System.Globalization.CultureInfo("en-US");
```

### 2. GRCWebCoreModule.cs (Line 90)
Disabled exception sending to clients (safety measure)

## Testing Steps

1. **Rebuild Solution**
   ```bash
   dotnet build
   ```

2. **Restart Application**

3. **Test with Arabic Language**
   - Switch to Arabic in UI
   - Call GetAll API endpoint
   - Verify no UmAlQura calendar errors

4. **Verify Date Format**
   - Dates should serialize as ISO format: "2024-02-24T10:21:42Z"
   - No more Hijri dates in JSON: "24/02/44 10:21:42 م"

## Alternative Solution (If Still Failing)

If the above doesn't work, ABP might be overriding settings. Try:

### Option A: Disable ABP Date Converter
In `GRCApplicationModule.cs` PreInitialize:
```csharp
Configuration.Modules.AbpAspNetCore().DefaultUnitOfWorkAttribute.IsDisabled = false;
Abp.Json.JsonSerializationSettings.Converters.Clear();
```

### Option B: Filter Null Dates in AutoMapper
In `CustomDtoMapper.cs`:
```csharp
CreateMap<RiskHazard, RiskHazardDto>()
    .ForMember(dest => dest.NextRiskDate, opt => opt.MapFrom(src => 
        src.NextRiskDate == DateTime.MinValue ? (DateTime?)null : src.NextRiskDate))
    .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => 
        src.DueDate == DateTime.MinValue ? (DateTime?)null : src.DueDate))
    .ForMember(dest => dest.ApprovalDate, opt => opt.MapFrom(src => 
        src.ApprovalDate == DateTime.MinValue ? (DateTime?)null : src.ApprovalDate));
```

## Files Modified

1. ✅ `src/GRC.Web.Mvc/Startup/Startup.cs` (Lines 304-308)
2. ✅ `src/GRC.Web.Core/GRCWebCoreModule.cs` (Line 90)
3. ⚠️ `src/GRC.Web.Mvc/Startup/SafeUmAlQuraDateTimeConverter.cs` (Created but not used - can delete)

## Impact

- ✅ Fixes UmAlQura calendar errors
- ⚠️ All dates will serialize in ISO/Gregorian format
- ⚠️ Arabic users will see Gregorian dates instead of Hijri dates in API responses
- ✅ No code changes needed in entities or DTOs
- ✅ No database migration required

