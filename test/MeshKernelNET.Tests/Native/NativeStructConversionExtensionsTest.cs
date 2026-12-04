using System;
using System.Collections.Generic;
using System.Linq;
using MeshKernelNET.Api;
using MeshKernelNET.Helpers;
using NetTopologySuite.Geometries;
using NUnit.Framework;

namespace MeshKernelNET.Tests.Native
{
    [TestFixture]
    public class NativeStructConversionExtensionsTest
    {
        private const double geometrySeparator = -999.0;
        private const double innerOuterSeparator = -998.0;

        [Test]
        public void ToLocationId_ReturnsCorrectIntValue_ForEachPropertyType([Values] LocationType locationType)
        {
            Assert.That(locationType.ToLocationId(), Is.EqualTo(Convert.ToInt32(locationType)));
        }

        [Test]
        public void ToPropertyId_ReturnsCorrectIntValue_ForEachPropertyType([Values] PropertyType propertyType)
        {
            Assert.That(propertyType.ToPropertyId(), Is.EqualTo(Convert.ToInt32(propertyType)));
        }

        [Test]
        public void ToOptionValue_ReturnsCorrectIntValue_ForEachPropertyType([Values] DeleteMeshInsidePolygonOptions options)
        {
            Assert.That(options.ToOptionValue(), Is.EqualTo(Convert.ToInt32(options)));
        }

        [Test]
        public void ToDirectionValue_ReturnsCorrectIntValue_ForEachPropertyType([Values] CurvilinearDirectionOptions direction)
        {
            Assert.That(direction.ToDirectionValue(), Is.EqualTo(Convert.ToInt32(direction)));
        }

        [Test]
        public void GivenOrthogonalizationParameters_ToOrthogonalizationParametersNative_ShouldCreateOrthogonalizationParametersNativeWithValidDefaults()
        {
            //Arrange
            var parameters = OrthogonalizationParameters.CreateDefault();

            // Act
            var nativeParameters = parameters.ToOrthogonalizationParametersNative();

            // Assert
            Assert.That(nativeParameters.OuterIterations, Is.EqualTo(parameters.OuterIterations));
            Assert.That(nativeParameters.BoundaryIterations, Is.EqualTo(parameters.BoundaryIterations));
            Assert.That(nativeParameters.InnerIterations, Is.EqualTo(parameters.InnerIterations));
            Assert.That(nativeParameters.OrthogonalizationToSmoothingFactor, Is.EqualTo(0.975));
        }

        [Test]
        public void GivenMakeGridParameters_ToMakeGridParametersNative_ShouldCreateValidMakeGridParametersNative()
        {
            //Arrange
            var makeGridParameters = MakeGridParameters.CreateDefault();

            // Act
            var native = makeGridParameters.ToMakeGridParametersNative();

            // Assert
            Assert.That(makeGridParameters.NumberOfColumns, Is.EqualTo(native.NumberOfColumns));
            Assert.That(makeGridParameters.NumberOfRows, Is.EqualTo(native.NumberOfRows));
            Assert.That(makeGridParameters.GridAngle, Is.EqualTo(native.GridAngle));
            Assert.That(makeGridParameters.OriginXCoordinate, Is.EqualTo(native.OriginXCoordinate));
            Assert.That(makeGridParameters.OriginYCoordinate, Is.EqualTo(native.OriginYCoordinate));
            Assert.That(makeGridParameters.XGridBlockSize, Is.EqualTo(native.XGridBlockSize));
            Assert.That(makeGridParameters.YGridBlockSize, Is.EqualTo(native.YGridBlockSize));
            Assert.That(makeGridParameters.UpperRightCornerXCoordinate, Is.EqualTo(native.UpperRightCornerXCoordinate));
            Assert.That(makeGridParameters.UpperRightCornerYCoordinate, Is.EqualTo(native.UpperRightCornerYCoordinate));
        }

        [Test]
        public void GivenCurvilinearParameters_ToCurvilinearParametersNative_ShouldCreateValidCurvilinearParametersNative()
        {
            //Arrange
            var parameters = CurvilinearParameters.CreateDefault();

            // Act
            var curvilinearParameters = parameters.ToCurvilinearParametersNative();

            // Assert
            Assert.That(curvilinearParameters.MRefinement, Is.EqualTo(parameters.MRefinement));
            Assert.That(curvilinearParameters.NRefinement, Is.EqualTo(parameters.NRefinement));
            Assert.That(curvilinearParameters.SmoothingIterations, Is.EqualTo(parameters.SmoothingIterations));
            Assert.That(curvilinearParameters.SmoothingParameter, Is.EqualTo(parameters.SmoothingParameter));
            Assert.That(curvilinearParameters.AttractionParameter, Is.EqualTo(parameters.AttractionParameter));
        }

        [Test]
        public void GivenSplinesToCurvilinearParameters_ToSplinesToCurvilinearParametersNative_ShouldCreateValidSplinesToCurvilinearParametersNative()
        {
            //Arrange
            var parameters = SplinesToCurvilinearParameters.CreateDefault();

            // Act
            var splinesToCurvilinearParameters = parameters.ToSplinesToCurvilinearParametersNative();

            // Assert
            Assert.That(splinesToCurvilinearParameters.AspectRatio, Is.EqualTo(parameters.AspectRatio));
            Assert.That(splinesToCurvilinearParameters.AspectRatioGrowFactor, Is.EqualTo(parameters.AspectRatioGrowFactor));
            Assert.That(splinesToCurvilinearParameters.AverageWidth, Is.EqualTo(parameters.AverageWidth));
            Assert.That(splinesToCurvilinearParameters.CurvatureAdaptedGridSpacing, Is.EqualTo(Convert.ToInt32(parameters.CurvatureAdaptedGridSpacing)));
            Assert.That(splinesToCurvilinearParameters.GrowGridOutside, Is.EqualTo(Convert.ToInt32(parameters.GrowGridOutside)));
            Assert.That(splinesToCurvilinearParameters.MaximumNumberOfGridCellsInTheUniformPart, Is.EqualTo(parameters.MaximumNumberOfGridCellsInTheUniformPart));
            Assert.That(splinesToCurvilinearParameters.GridsOnTopOfEachOtherTolerance, Is.EqualTo(parameters.GridsOnTopOfEachOtherTolerance));
            Assert.That(splinesToCurvilinearParameters.MinimumCosineOfCrossingAngles, Is.EqualTo(parameters.MinimumCosineOfCrossingAngles));
            Assert.That(splinesToCurvilinearParameters.CheckFrontCollisions, Is.EqualTo(Convert.ToInt32(parameters.CheckFrontCollisions)));
            Assert.That(splinesToCurvilinearParameters.RemoveSkinnyTriangles, Is.EqualTo(Convert.ToInt32(parameters.RemoveSkinnyTriangles)));
        }

        [Test]
        public void GivenBoundingBox_ToBoundingBoxNative_ShouldCreateValidBoundingBoxNative()
        {
            //Arrange
            var boundingBox = BoundingBox.CreateDefault();

            // Act
            var boundingBoxNative = boundingBox.ToBoundingBoxNative();

            // Assert
            Assert.That(boundingBox.xLowerLeft, Is.EqualTo(double.MinValue));
            Assert.That(boundingBox.yLowerLeft, Is.EqualTo(double.MinValue));
            Assert.That(boundingBox.xUpperRight, Is.EqualTo(double.MaxValue));
            Assert.That(boundingBox.yUpperRight, Is.EqualTo(double.MaxValue));

            Assert.That(boundingBoxNative.xLowerLeft, Is.EqualTo(double.MinValue));
            Assert.That(boundingBoxNative.yLowerLeft, Is.EqualTo(double.MinValue));
            Assert.That(boundingBoxNative.xUpperRight, Is.EqualTo(double.MaxValue));
            Assert.That(boundingBoxNative.yUpperRight, Is.EqualTo(double.MaxValue));
        }

        [Test]
        public void GivenAMultiPolygon_ToDisposableGeometryList_ShouldConvertToValidDisposableGeometryList()
        {
            //Arrange
            var polygonWithHole = new Polygon(new LinearRing(new[] { new Coordinate(0, 0), new Coordinate(10, 0), new Coordinate(10, 10), new Coordinate(0, 10), new Coordinate(0, 0), }), new LinearRing[]
            {
                // add interior ring (hole)
                new LinearRing(new[] { new Coordinate(3, 3), new Coordinate(7, 3), new Coordinate(7, 7), new Coordinate(3, 7), new Coordinate(3, 3), }),
            });
            var polygon2 = new Polygon(new LinearRing(new[] { new Coordinate(5, 5), new Coordinate(15, 5), new Coordinate(15, 15), new Coordinate(5, 15), new Coordinate(5, 5), }));

            var multiPolygon = new List<Polygon>(new[] { polygonWithHole, polygon2 });

            // Act
            var disposableGeometryList = multiPolygon.ToDisposableGeometryList(geometrySeparator, -998.0);

            // Assert
            int expected = polygonWithHole.ExteriorRing.Coordinates.Length +
                           polygonWithHole.InteriorRings[0].Coordinates.Length +
                           polygon2.Coordinates.Length;

            Assert.That(disposableGeometryList.NumberOfCoordinates, Is.EqualTo(expected + 2));

            double[] expectedXCoordinates = new[] { 0, 10, 10, 0, 0, innerOuterSeparator, 3, 7, 7, 3, 3, geometrySeparator, 5, 15, 15, 5, 5 };
            double[] expectedYCoordinates = new[] { 0, 0, 10, 10, 0, innerOuterSeparator, 3, 3, 7, 7, 3, geometrySeparator, 5, 5, 15, 15, 5 };
            double[] expectedZCoordinates = new[] { 0, 0, 0, 0, 0, innerOuterSeparator, 0, 0, 0, 0, 0, geometrySeparator, 0, 0, 0, 0, 0 };

            Assert.That(disposableGeometryList.XCoordinates, Is.EqualTo(expectedXCoordinates));
            Assert.That(disposableGeometryList.YCoordinates, Is.EqualTo(expectedYCoordinates));
            Assert.That(disposableGeometryList.Values, Is.EqualTo(expectedZCoordinates));
        }

        [Test]
        public void GivenACoordinateArray_ToDisposableGeometryList_ShouldConvertToValidDisposableGeometryList()
        {
            //Arrange
            var coordinates = new[] { new Coordinate(0, 0), new Coordinate(1, 1), new Coordinate(2, 2), };

            // Act
            var disposableGeometryList = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Assert
            var expectedXCoordinates = new[] { 0, 1, 2 };
            var expectedYCoordinates = new[] { 0, 1, 2 };
            var expectedZCoordinates = new[] { 0, 0, 0 };

            Assert.Multiple(() =>
            {
                Assert.That(disposableGeometryList.XCoordinates, Is.EqualTo(expectedXCoordinates));
                Assert.That(disposableGeometryList.YCoordinates, Is.EqualTo(expectedYCoordinates));
                Assert.That(disposableGeometryList.Values, Is.EqualTo(expectedZCoordinates));
                Assert.That(disposableGeometryList.NumberOfCoordinates, Is.EqualTo(3));
                Assert.That(disposableGeometryList.GeometrySeparator, Is.EqualTo(geometrySeparator));
                Assert.That(disposableGeometryList.InnerOuterSeparator, Is.EqualTo(innerOuterSeparator));
            });
        }

        [Test]
        public void GivenACoordinateArray_WithSingleCoordinate_ToDisposableGeometryList_ShouldConvertToValidDisposableGeometryList()
        {
            //Arrange
            var coordinates = new[] { new CoordinateZ(1.23, 4.56, 7.89) };

            // Act
            var disposableGeometryList = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(disposableGeometryList.XCoordinates, Is.EqualTo(new[] { 1.23 }));
                Assert.That(disposableGeometryList.YCoordinates, Is.EqualTo(new[] { 4.56 }));
                Assert.That(disposableGeometryList.Values, Is.EqualTo(new[] { 7.89 }));
                Assert.That(disposableGeometryList.NumberOfCoordinates, Is.EqualTo(1));
                Assert.That(disposableGeometryList.GeometrySeparator, Is.EqualTo(geometrySeparator));
                Assert.That(disposableGeometryList.InnerOuterSeparator, Is.EqualTo(innerOuterSeparator));
            });
        }

        [Test]
        public void GivenACoordinateCollection_ToDisposableGeometryList_ShouldConvertToValidDisposableGeometryList()
        {
            //Arrange
            IEnumerable<Coordinate> coordinates = new[] { new Coordinate(0, 0), new Coordinate(1, 1), new Coordinate(2, 2), }.AsEnumerable();

            // Act
            var disposableGeometryList = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Assert
            var expectedXCoordinates = new[] { 0, 1, 2 };
            var expectedYCoordinates = new[] { 0, 1, 2 };
            var expectedZCoordinates = new[] { 0, 0, 0 };

            Assert.Multiple(() =>
            {
                Assert.That(disposableGeometryList.XCoordinates, Is.EqualTo(expectedXCoordinates));
                Assert.That(disposableGeometryList.YCoordinates, Is.EqualTo(expectedYCoordinates));
                Assert.That(disposableGeometryList.Values, Is.EqualTo(expectedZCoordinates));
                Assert.That(disposableGeometryList.NumberOfCoordinates, Is.EqualTo(3));
                Assert.That(disposableGeometryList.GeometrySeparator, Is.EqualTo(geometrySeparator));
                Assert.That(disposableGeometryList.InnerOuterSeparator, Is.EqualTo(innerOuterSeparator));
            });
        }

        [Test]
        public void GivenACoordinateCollection_WithSingleCoordinate_ToDisposableGeometryList_ShouldConvertToValidDisposableGeometryList()
        {
            //Arrange
            IEnumerable<Coordinate> coordinates = new[] { new CoordinateZ(1.23, 4.56, 7.89) }.AsEnumerable();

            // Act
            var disposableGeometryList = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(disposableGeometryList.XCoordinates, Is.EqualTo(new[] { 1.23 }));
                Assert.That(disposableGeometryList.YCoordinates, Is.EqualTo(new[] { 4.56 }));
                Assert.That(disposableGeometryList.Values, Is.EqualTo(new[] { 7.89 }));
                Assert.That(disposableGeometryList.NumberOfCoordinates, Is.EqualTo(1));
                Assert.That(disposableGeometryList.GeometrySeparator, Is.EqualTo(geometrySeparator));
                Assert.That(disposableGeometryList.InnerOuterSeparator, Is.EqualTo(innerOuterSeparator));
            });
        }

        [Test]
        public void GivenCoordinatesWithZ_ToDisposableGeometryList_ShouldKeepZValues()
        {
            //Arrange
            var coordinates = new Coordinate[] { new CoordinateZ(0, 0, 1), new CoordinateZ(1, 0, 2), new CoordinateZ(1, 1, 3), new CoordinateZ(0, 0, 1), };
            var polygons = new List<Polygon> { new Polygon(new LinearRing(coordinates)) };

            // Act
            var fromCoordinates = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);
            var fromPolygons = polygons.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Assert
            var expectedZCoordinates = new[] { 1.0, 2.0, 3.0, 1.0 };

            Assert.Multiple(() =>
            {
                Assert.That(fromCoordinates.Values, Is.EqualTo(expectedZCoordinates));
                Assert.That(fromPolygons.Values, Is.EqualTo(expectedZCoordinates));
            });
        }

        [Test]
        public void GivenACollectionOfFeatures_ToFeatureList_ShouldConvertToValidFeatureList()
        {
            //Arrange
            var coordinates = new[] { new Coordinate(0.0, 0.0), new Coordinate(1.0, 1.0), new Coordinate(2.0, 2.0), new Coordinate(0.0, 0.0), new Coordinate(-999.0, -999.0), new Coordinate(-998.0, -998.0) };
            var disposableGeometryList = coordinates.ToDisposableGeometryList(geometrySeparator, innerOuterSeparator);

            // Act
            ICollection<Polygon> featureList = disposableGeometryList.ToPolygonList();

            // Assert
            var expectedXCoordinates = new[] { 0, 1, 2, 0 };
            var expectedYCoordinates = new[] { 0, 1, 2, 0 };

            Coordinate[] coordinateArray = featureList.ToArray()[0].Coordinates;

            for (var i = 0; i < coordinateArray.Length - 1; i++)
            {
                Assert.That(coordinateArray[i].X, Is.EqualTo(expectedXCoordinates[i]));
                Assert.That(coordinateArray[i].Y, Is.EqualTo(expectedYCoordinates[i]));
            }
        }
    }
}