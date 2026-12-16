/* Empiria Central *******************************************************************************************
*                                                                                                            *
*  Module   : Documents                                    Component : Web Api                               *
*  Assembly : Empiria.Central.WebApi.dll                   Pattern   : Web Api Controller                    *
*  Type     : DocumentController                           License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Web API used to retrive and update documents.                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.WebApi;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Empiria.Documents.WebApi {

  /// <summary>Web API used to retrive and update documents.</summary>
  public class FileSystemController : WebApiController {

    #region Web Apis

    private const string BASE_FOLDER = @"D:\sicofin.documents\cfdis";
    //private const string BASE_FOLDER = @"c:\dsp\docs";

    [HttpGet]
    [Route("v2/file-services-sicofin/download/{fileName}")]
    public HttpResponseMessage DownloadFile([FromUri] string fileName) {

      // Path.GetFileName elimina cualquier "..\" o subcarpeta que intenten colar
      string safeName = Path.GetFileName(fileName);

      if (string.IsNullOrWhiteSpace(safeName)) {
        return base.Request.CreateResponse(HttpStatusCode.BadRequest);
      }

      string fullPath = Path.Combine(BASE_FOLDER, safeName);

      if (!File.Exists(fullPath)) {
        return base.Request.CreateResponse(HttpStatusCode.NotFound);
      }

      var response = new HttpResponseMessage(HttpStatusCode.OK) {
        Content = new StreamContent(File.OpenRead(fullPath))
      };

      response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
      response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = safeName };

      return response;
    }

    #endregion Web Apis

  }  // class DocumentController

}  // namespace Empiria.Documents.WebApi
