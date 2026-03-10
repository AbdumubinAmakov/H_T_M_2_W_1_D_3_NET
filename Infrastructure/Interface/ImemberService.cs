using System;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Interface;

public interface IMemberService
{
    Task<IEnumerable<Member>> GetAllMembersAsync();
    Task<Member> GetMemberByIdAsync(int id);
    Task<int> AddMemberAsync(Member member);
    Task<bool> UpdateMemberAsync(Member member);
    Task<bool> DeleteMemberAsync(int id);

    // Task<IActionResult> GetAllMembers();
    // Task<IActionResult> GetMemberById(int id);
    // Task<IActionResult> AddMember([FromBody] Member member);
    // Task<IActionResult> UpdateMember([FromBody] Member member);
    // Task<IActionResult> DeleteMember(int id);

}
