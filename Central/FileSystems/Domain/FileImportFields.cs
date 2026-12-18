/* Empiria Central *******************************************************************************************
*                                                                                                            *
*  Module   : FileSystems                                Component : Adapters Layer                          *
*  Assembly : Empiria.Central.dll                        Pattern   : Input Fields DTO                        *
*  Type     : FileImportFields                            icense   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Input fields DTO used to create and update files importes fields.                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;

namespace Empiria.Central{

  public class FileImportFields {

    public int FileTypeId {
      get; set;
    }

    public int ContractId {
      get; set;
    }

    public string FileName {
      get;set;
    }

  } // class FileImportFields

}  // namespace Empiria.File.Systems
