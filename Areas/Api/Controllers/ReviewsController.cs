using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api/reviews")]
    public class ReviewsController : ApiController
    {
        private readonly IReviewRepository _reviewRepo = new ReviewRepository();
        [Route("{productId:int}")]
        [HttpGet]
        public IHttpActionResult GetByProduct(int productId)
        {
            try
            {
                var reviews = _reviewRepo.GetByProductId(productId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception("Lỗi khi lấy danh sách review: " + ex.Message));
            }
        }

        [Route("")]
        [HttpPost]
        public IHttpActionResult PostReview(ReviewSubmitView model)
        {
            var currentUser = HttpContext.Current.Session["CurrentUser"] as UserView;
            if (currentUser == null)
            {
                return Unauthorized();
            }

            try
            {
                _reviewRepo.Add(currentUser.Id, model);
                return Ok(new { success = true, message = "Gửi đánh giá thành công!" });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("PostReview error: " + ex.Message + " | Stack: " + ex.StackTrace);
                return InternalServerError(new Exception("Lỗi khi thêm review: " + ex.Message));
            }
        }
    }

    [RoutePrefix("api/images")]
    public class ImagesController : ApiController
    {
        [Route("upload")]
        [HttpPost]
        public IHttpActionResult Upload()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                var file = httpRequest.Files[0];
                if (file == null || file.ContentLength == 0)
                {
                    return BadRequest("Invalid file.");
                }

                string root = HttpContext.Current.Server.MapPath("~/content/img/reviews/");
                if (!Directory.Exists(root))
                {
                    Directory.CreateDirectory(root);
                    System.Security.AccessControl.DirectorySecurity ds = Directory.GetAccessControl(root);
                    ds.AddAccessRule(new System.Security.AccessControl.FileSystemAccessRule("IIS_IUSRS", System.Security.AccessControl.FileSystemRights.Modify, System.Security.AccessControl.AccessControlType.Allow));
                    Directory.SetAccessControl(root, ds);
                }

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("Unsupported file format. Please upload JPG, JPEG, PNG, or GIF.");
                }

                if (file.ContentLength > 10 * 1024 * 1024)
                {
                    return BadRequest("File size exceeds 10MB limit.");
                }

                string fileName = Guid.NewGuid().ToString() + fileExtension;
                string path = Path.Combine(root, fileName);

                file.SaveAs(path);

                if (!File.Exists(path))
                {
                    throw new Exception("File save operation failed.");
                }

                string url = "/content/img/reviews/" + fileName;
                return Ok(new { FilePath = url });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("Upload error: " + ex.Message + " | Stack: " + ex.StackTrace);
                return InternalServerError(new Exception("Lỗi khi upload ảnh: " + ex.Message));
            }
        }
    }
}