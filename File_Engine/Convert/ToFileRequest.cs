/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.oM.Adapters.File;
using BH.oM.Base.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Engine.Adapters.File
{
    public static partial class Convert
    {
        /***************************************************/
        /*** Methods                                     ***/
        /***************************************************/

        [Description("Converts a FileDirRequest to a FileRequest, preserving file-related filter settings.")]
        [Input("fdr", "The FileDirRequest to convert to a FileRequest.")]
        [Output("fileRequest", "A FileRequest derived from the file-related settings of the provided FileDirRequest.")]
        public static oM.Adapters.File.FileRequest ToFileRequest(this FileDirRequest fdr)
        {
            return new FileRequest()
            {
                Location = fdr.Location,
                IncludeFileContents = fdr.IncludeFileContents,
                SearchSubdirectories = fdr.SearchSubdirectories,
                MaxFiles = fdr.MaxFiles,
                MaxNesting = fdr.MaxNesting,
            };
        }

        /***************************************************/
    }
}







