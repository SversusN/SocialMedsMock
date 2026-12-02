using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMedsMock.Models;
using SocialMedsMock.Services;

namespace SocialMedsMock.Controllers
{
    [ApiController]
    [Route("api/v1/sales")]
    [Authorize] // Требуем авторизацию для всего контроллера
    public class SalesController : ControllerBase
    {
        // POST /api/v1/sales/auth - НЕ требует авторизации
        [HttpPost("auth")]
        [AllowAnonymous] // Разрешаем анонимный доступ к методу аутентификации
        public ActionResult<AuthResponse> Auth([FromBody] object request)
        {
            return Ok(MockDataFactory.GetAuthResponse());
        }

        // POST /api/v1/sales/recipient/search
        [HttpPost("recipient/search")]
        public ActionResult<RecipientSearchResponse> RecipientSearch([FromBody] object request)
        {
            return Ok(MockDataFactory.GetRecipientSearchResponse());
        }

        // GET /api/v1/sales/holds/{applicationId}
        [HttpGet("holds/{applicationId}")]
        public ActionResult<HoldsResponse> GetHolds([FromRoute] string applicationId)
        {
            return Ok(MockDataFactory.GetHoldsResponse());
        }

        // GET /api/v1/sales/journal
        [HttpGet("journal")]
        public ActionResult<JournalResponse> GetJournal(
            [FromQuery] string startDate,
            [FromQuery] string endDate,
            [FromQuery] int limit = 50,
            [FromQuery] int offset = 0)
        {
            return Ok(MockDataFactory.GetJournalResponse());
        }

        // POST /api/v1/sales/holds
        [HttpPost("holds")]
        public ActionResult<CreateHoldResponse> CreateHold(
            [FromHeader(Name = "idempotency-key")] string idempotencyKey,
            [FromBody] object request)
        {
            return Ok(MockDataFactory.GetCreateHoldResponse());
        }

        // POST /api/v1/sales/holds/{id}/reverse
        [HttpPost("holds/{id}/reverse")]
        public ActionResult<ReverseHoldResponse> ReverseHold(
            [FromRoute] string id,
            [FromHeader(Name = "idempotency-key")] string idempotencyKey)
        {
            return Ok(MockDataFactory.GetReverseHoldResponse());
        }

        // POST /api/v1/sales/holds/{id}/capture
        [HttpPost("holds/{id}/capture")]
        public ActionResult<CaptureHoldResponse> CaptureHold(
            [FromRoute] string id,
            [FromHeader(Name = "idempotency-key")] string idempotencyKey,
            [FromBody] object request)
        {
            return Ok(MockDataFactory.GetCaptureHoldResponse());
        }
    }
}
