// namespace BlazorServer.Auth;

// public class AuthHeaderHandler : DelegatingHandler
// {  // cho phép can thiệp vào request trước khi gửi


//     private readonly TokenProvider _tokenProvider;
    
//     public AuthHeaderHandler(TokenProvider tokenProvider)
//         => _tokenProvider = tokenProvider;

//     protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
//     {
//         if (!string.IsNullOrWhiteSpace(_tokenProvider.Token))
//             request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenProvider.Token);
//         return await base.SendAsync(request, ct);
//     }
// }



// ------- NẾU KHÔNG TẠO CLASS NÀY THÌ PHẢI VIẾT LẠI HÀM AttachAuthHeader() TRONG MỖI ApiClient TRƯỚC KHI Request ------- //