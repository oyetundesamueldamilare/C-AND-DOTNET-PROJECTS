// User Registration
[HttpPost("register")]
public IActionResult Register(UserRegisterDto dto)
{
    if (_userService.Exists(dto.Email, dto.Phone))
        return BadRequest("Email or phone already exists");

    var otp = _otpService.GenerateOtp(dto.Email);
    _userService.CreateUnverifiedUser(dto, otp);

    return Ok(new { message = "OTP sent to email" });
}

// Verify OTP
[HttpPost("verify")]
public IActionResult VerifyOtp(VerifyOtpDto dto)
{
    var result = _otpService.ValidateOtp(dto.Email, dto.Otp);
    if (!result) return BadRequest("Invalid or expired OTP");

    _userService.ActivateUser(dto.Email);
    return Ok(new { message = "Account verified successfully" });
}

// Place Order
[HttpPost("orders")]
public IActionResult PlaceOrder(OrderDto dto)
{
    var validation = _orderService.ValidateCart(dto.Items);
    if (!validation.IsValid) return BadRequest(validation.Message);

    var order = _orderService.CreateOrder(dto);
    return Ok(new { orderId = order.Id, status = order.Status });
}