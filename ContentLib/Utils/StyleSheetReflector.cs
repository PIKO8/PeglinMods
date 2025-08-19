namespace ContentLib.Utils;

using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

public static class StyleSheetReflector
{
    public static List<TMP_Style> GetStyles(TMP_StyleSheet styleSheet)
    {
        if (styleSheet == null)
        {
            throw new ArgumentNullException(nameof(styleSheet), 
                "TMP_StyleSheet cannot be null!");
        }

        try
        {
            // Try to get the internal 'styles' property first
            var stylesProperty = typeof(TMP_StyleSheet).GetProperty("styles", 
                BindingFlags.Instance | BindingFlags.NonPublic);
            
            if (stylesProperty == null)
            {
                throw new InvalidOperationException(
                    "Failed to find internal 'styles' property in TMP_StyleSheet. " +
                    "The TextMeshPro version might have changed.");
            }

            var styles = stylesProperty.GetValue(styleSheet) as List<TMP_Style>;
            
            if (styles == null)
            {
                throw new InvalidOperationException(
                    "'styles' property found but returned null. " +
                    "Styles might not be initialized yet.");
            }

            return styles;
        }
        catch (TargetInvocationException ex)
        {
            throw new InvalidOperationException(
                "Reflection failed while accessing styles. " +
                "Inner exception: " + ex.InnerException?.Message, ex);
        }
        catch (Exception propertyEx)
        {
            // Fallback to direct field access if property failed
            try
            {
                var styleListField = typeof(TMP_StyleSheet).GetField("m_StyleList", 
                    BindingFlags.Instance | BindingFlags.NonPublic);
                
                if (styleListField == null)
                {
                    throw new InvalidOperationException(
                        "Failed to find 'm_StyleList' field in TMP_StyleSheet. " +
                        "Please verify your TextMeshPro version.");
                }

                var styles = styleListField.GetValue(styleSheet) as List<TMP_Style>;
                
                if (styles == null)
                {
                    throw new InvalidOperationException(
                        "'m_StyleList' field found but returned null. " +
                        "Try calling RefreshStyles() first.");
                }

                return styles;
            }
            catch (Exception fieldEx)
            {
                throw new AggregateException(
                    "Failed to retrieve styles through both 'styles' property and 'm_StyleList' field. " +
                    "Error details:", 
                    new[] { propertyEx, fieldEx });
            }
        }
    }
}