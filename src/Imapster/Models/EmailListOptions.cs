namespace Imapster.Models;

/// <summary>Date-range options of the email list filter.</summary>
public enum EmailDateFilter
{
    AnyTime,
    Today,
    ThisWeek,
    ThisMonth,
}

/// <summary>Attachment options of the email list filter.</summary>
public enum EmailAttachmentFilter
{
    Any,
    WithAttachments,
    WithoutAttachments,
}

/// <summary>Fields the email list can be sorted by.</summary>
public enum EmailSortField
{
    From,
    To,
    Date,
    Subject,
    Size,
}

/// <summary>Result of the email list filter popup.</summary>
/// <param name="Category">Selected AI category, or null for all.</param>
/// <param name="From">Sender search text, or null for anyone.</param>
/// <param name="Date">Date-range filter.</param>
/// <param name="Attachments">Attachment filter.</param>
public sealed record EmailFilterResult(string? Category, string? From, EmailDateFilter Date, EmailAttachmentFilter Attachments);

/// <summary>Result of the email list sort popup.</summary>
/// <param name="Field">Field to sort by.</param>
/// <param name="Descending">True for descending order.</param>
public sealed record EmailSortResult(EmailSortField Field, bool Descending);