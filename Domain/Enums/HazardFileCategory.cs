//-----------------------------------------------------------------------
// <copyright file="HazardFileCategory.cs" company="SMS Safety Management System">
//     Author: SMS Development Team
//     Copyright (c) 2024 SMS Safety Management System. All rights reserved.
//     Description: Enumeration defining category classifications for SMS hazardfile management.
//                  Domain enumeration defining valid states and classifications
//                  for business entities and processes.
// </copyright>
//-----------------------------------------------------------------------

namespace SMS_Domain.Enums;

/// <summary>
/// Workflow/source classification for a hazard file.
/// Values are persisted to SQL in uppercase; names are used for display.
/// </summary>
public abstract class HazardFileCategory : BaseEnum<HazardFileCategory>
{
    protected HazardFileCategory(string value, string name, string description, int displayOrder)
        : base(value, name)
    {
        Description = description;
        DisplayOrder = displayOrder;
    }

    public string Description { get; }
    public int DisplayOrder { get; }
    public bool IsSensitive => this == ExternalSubmitted || this == Investigation || this == Mitigation;

    #region Hazard File Category Types

    /// <summary>Photo/image files for visual documentation</summary>
    public static readonly HazardFileCategory ExternalSubmitted = new ExternalSubmittedCategory();

    /// <summary>Document files for formal documentation</summary>
    public static readonly HazardFileCategory InternalSubmitted = new InternalSubmittedCategory();

    /// <summary>Video files for dynamic documentation</summary>
    public static readonly HazardFileCategory Investigation = new InvestigationCategory();

    /// <summary>Audio files for recorded information</summary>
    public static readonly HazardFileCategory Mitigation = new MitigationCategory();

    #endregion

    #region Implementations

    private sealed class ExternalSubmittedCategory : HazardFileCategory
    {
        public ExternalSubmittedCategory() : base("EXTERNAL_SUBMITTED", "External Submitted",
            "Files submitted through the external API.", 1)
        {
        }
    }

    private sealed class InternalSubmittedCategory : HazardFileCategory
    {
        public InternalSubmittedCategory() : base("INTERNAL_SUBMITTED", "Internal Submitted",
            "Files submitted through internal hazard reporting.", 2)
        {
        }
    }

    private sealed class InvestigationCategory : HazardFileCategory
    {
        public InvestigationCategory() : base("INVESTIGATION", "Investigation",
            "Files submitted as investigation evidence.", 3)
        {
        }
    }

    private sealed class MitigationCategory : HazardFileCategory
    {
        public MitigationCategory() : base("MITIGATION", "Mitigation",
            "Files supporting a mitigation.", 4)
        {
        }
    }

    #endregion

    /// <summary>
    /// Gets all available file category values
    /// </summary>
    public static IEnumerable<HazardFileCategory> GetAllValues()
    {
        return typeof(HazardFileCategory)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(field => field.FieldType == typeof(HazardFileCategory))
            .Select(field => (HazardFileCategory)field.GetValue(null)!)
            .OrderBy(category => category.DisplayOrder);
    }

    public static HazardFileCategory? FromValueOrNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : GetAllValues().FirstOrDefault(category => string.Equals(category.Value, value.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
