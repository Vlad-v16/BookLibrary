namespace BookLibrary.Application.Lending.Dtos;

/// <summary>
/// DTO читача для передачі назовні (не розкриває внутрішній Value Object Email чи методи домену).
/// </summary>
public sealed record MemberDto(
    Guid Id,
    string FullName,
    string Email,
    string MemberType,
    int MaxActiveLoans);

/// <summary>
/// Вхідний DTO для реєстрації нового читача (POST /api/members).
/// </summary>
public sealed record RegisterMemberRequestDto(
    string FullName,
    string Email,
    string MemberType = "Standard");
