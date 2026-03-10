using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;

namespace Infrastructure.Services;

public class MemberService
{
    private readonly DateContext context = new();

    // Add Member
    public async Task<int> AddMemberAsync(Member member)
    {
        using var connection = context.GetDbConnection();

        var sql = @"INSERT INTO Members (FullName, Phone, Email, MembershipDate)
                    VALUES (@FullName, @Phone, @Email, @MembershipDate)
                    RETURNING MemberId";

        var result = await connection.ExecuteScalarAsync<int>(sql, member);

        return result;
    }

    // Get All Members
    public async Task<IEnumerable<Member>> GetAllMembersAsync()
    {
        using var connection = context.GetDbConnection();

        var sql = "SELECT * FROM Members ORDER BY MemberId";

        var members = await connection.QueryAsync<Member>(sql);

        return members;
    }

    // Get Member By Id
    public async Task<Member?> GetMemberByIdAsync(int memberId)
    {
        using var connection = context.GetDbConnection();

        var sql = "SELECT * FROM Members WHERE MemberId=@MemberId";

        var member = await connection.QuerySingleOrDefaultAsync<Member>(sql, new { MemberId = memberId });

        return member;
    }

    // Update Member
    public async Task<bool> UpdateMemberAsync(Member member)
    {
        using var connection = context.GetDbConnection();

        var sql = @"UPDATE Members
                    SET FullName=@FullName,
                        Phone=@Phone,
                        Email=@Email,
                        MembershipDate=@MembershipDate
                    WHERE MemberId=@MemberId";

        var result = await connection.ExecuteAsync(sql, member);

        return result > 0;
    }

    // Delete Member
    public async Task<bool> DeleteMemberAsync(int memberId)
    {
        using var connection = context.GetDbConnection();

        var checkSql = @"SELECT COUNT(*)
                         FROM Borrowings
                         WHERE MemberId=@MemberId AND ReturnDate IS NULL";

        var activeBorrowings =
            await connection.ExecuteScalarAsync<int>(checkSql, new { MemberId = memberId });

        if (activeBorrowings > 0)
            return false;

        var sql = "DELETE FROM Members WHERE MemberId=@MemberId";

        var result = await connection.ExecuteAsync(sql, new { MemberId = memberId });

        return result > 0;
    }
}
