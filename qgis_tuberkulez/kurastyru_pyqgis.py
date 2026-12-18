import csv, os, sys
from qgis.core import (QgsApplication, QgsVectorLayer, QgsProject, QgsVectorFileWriter, QgsFields, QgsField,
    QgsFeature, QgsCoordinateReferenceSystem, QgsCoordinateTransformContext, QgsGraduatedSymbolRenderer,
    QgsRendererRange, QgsFillSymbol, QgsPalLayerSettings, QgsTextFormat, QgsTextBufferSettings,
    QgsVectorLayerSimpleLabeling, QgsPrintLayout, QgsLayoutItemMap, QgsLayoutItemLabel, QgsLayoutItemLegend,
    QgsLayoutItemScaleBar, QgsLayoutItemPicture, QgsLayoutPoint, QgsLayoutSize, QgsUnitTypes,
    QgsLayoutExporter, QgsLayoutItemAttributeTable, QgsLayoutFrame, QgsLayoutTableColumn, QgsRectangle,
    QgsGeometry, QgsLayoutMeasurement, QgsLayoutItemPage)
from qgis.PyQt.QtCore import QVariant, Qt
from qgis.PyQt.QtGui import QColor, QFont

NE, OUT = sys.argv[1], sys.argv[2]
app = QgsApplication([], False); app.initQgis()

data = {r["ne_name"]: r for r in csv.DictReader(open(f"{OUT}/data/tuberkulez_2021.csv", encoding="utf-8"))}

src = QgsVectorLayer(NE, "ne", "ogr")
src.setSubsetString("\"adm0_a3\" = 'KAZ'")
fields = QgsFields()
for n, t in [("oblys", QVariant.String), ("halyk_myn", QVariant.Int), ("jagdai_sany", QVariant.Int),
             ("jiilik_100k", QVariant.Double), ("ulesi_pct", QVariant.Double)]:
    fields.append(QgsField(n, t))
gpkg = f"{OUT}/data/oblystar.gpkg"
opts = QgsVectorFileWriter.SaveVectorOptions(); opts.driverName = "GPKG"; opts.layerName = "tuberkulez_2021"
w = QgsVectorFileWriter.create(gpkg, fields, src.wkbType(), QgsCoordinateReferenceSystem("EPSG:4326"),
                               QgsCoordinateTransformContext(), opts)
n = 0
for f in src.getFeatures():
    r = data[f["name"]]
    nf = QgsFeature(fields)
    nf.setGeometry(f.geometry().simplify(0.005))
    nf.setAttributes([r["oblys"], int(r["halyk_myn"]), int(r["jagdai_sany"]), float(r["jiilik_100k"]), float(r["ulesi_pct"])])
    w.addFeature(nf); n += 1
del w
assert n == 16, n

proj = QgsProject.instance()
proj.setCrs(QgsCoordinateReferenceSystem("ESRI:102025"))  # Asia North Albers Equal Area
proj.setTitle("Туберкулездің облыстар бойынша таралуы")
lyr = QgsVectorLayer(f"data/oblystar.gpkg|layername=tuberkulez_2021".replace("data/", f"{OUT}/data/"),
                     "Туберкулез, үлесі (%)", "ogr")
assert lyr.isValid()

# graduated choropleth on percent share
classes = [(0, 5.0, "5 %-ға дейін", "#fee5d9"), (5.0, 6.0, "5,1 – 6 %", "#fcae91"),
           (6.0, 8.0, "6,1 – 8 %", "#fb6a4a"), (8.0, 10.0, "8,1 – 10 %", "#de2d26"),
           (10.0, 100, "10 %-дан жоғары", "#a50f15")]
ranges = []
for lo, hi, lab, col in classes:
    s = QgsFillSymbol.createSimple({"color": col, "outline_color": "#4d4d4d", "outline_width": "0.3"})
    ranges.append(QgsRendererRange(lo, hi, s, lab))
lyr.setRenderer(QgsGraduatedSymbolRenderer("ulesi_pct", ranges))

pal = QgsPalLayerSettings()
pal.fieldName = "CASE WHEN \"oblys\" LIKE 'Түркістан%' THEN 'Түркістан обл.\\n+ Шымкент қ.' ELSE replace(\"oblys\", ' облысы', '') END || '\\n' || format_number(\"ulesi_pct\", 1) || ' %'"
pal.isExpression = True
pal.placement = QgsPalLayerSettings.OverPoint
pal.displayAll = True
tf = QgsTextFormat(); tf.setFont(QFont("Arial")); tf.setSize(7.5); tf.setColor(QColor("#1a1a1a"))
b = QgsTextBufferSettings(); b.setEnabled(True); b.setSize(0.8); b.setColor(QColor(255, 255, 255, 220))
tf.setBuffer(b); pal.setFormat(tf); pal.priority = 5
lyr.setLabeling(QgsVectorLayerSimpleLabeling(pal)); lyr.setLabelsEnabled(True)
proj.addMapLayer(lyr)

# ---------- print layout A4 landscape ----------
lay = QgsPrintLayout(proj); lay.initializeDefaults(); lay.setName("Туберкулез картасы")
lay.pageCollection().page(0).setPageSize("A4", QgsLayoutItemPage.Landscape)
mm = QgsUnitTypes.LayoutMillimeters

def label(text, x, y, w, h, size, bold=False, align=Qt.AlignLeft):
    it = QgsLayoutItemLabel(lay); it.setText(text)
    f = QgsTextFormat(); fo = QFont("Arial"); fo.setBold(bold); f.setFont(fo); f.setSize(size)
    it.setTextFormat(f); it.setHAlign(align)
    lay.addLayoutItem(it); it.attemptMove(QgsLayoutPoint(x, y, mm)); it.attemptResize(QgsLayoutSize(w, h, mm))
    return it

label("Қазақстан облыстары бойынша туберкулездің таралуы", 10, 6, 277, 10, 18, True, Qt.AlignHCenter)
label("Жаңадан тіркелген жағдайлардың облыстар арасындағы үлесі, % (2021 ж., облыстардың 2021 жылғы шекарасы)",
      10, 15, 277, 7, 10, False, Qt.AlignHCenter)

mp = QgsLayoutItemMap(lay); mp.setLayers([lyr]); mp.setCrs(proj.crs())
lay.addLayoutItem(mp); mp.attemptMove(QgsLayoutPoint(8, 24, mm)); mp.attemptResize(QgsLayoutSize(190, 160, mm))
from qgis.core import QgsCoordinateTransform
_ct = QgsCoordinateTransform(lyr.crs(), proj.crs(), proj)
ext = QgsRectangle(); ext.setMinimal()
for _f in lyr.getFeatures():
    _g = QgsGeometry(_f.geometry()); _g.transform(_ct); ext.combineExtentWith(_g.boundingBox())
ext.scale(1.04); mp.zoomToExtent(ext)
mp.setFrameEnabled(True); mp.setBackgroundColor(QColor("#eaf2f8"))

leg = QgsLayoutItemLegend(lay); leg.setLinkedMap(mp); leg.setTitle("Үлесі, %")
leg.setAutoUpdateModel(False)
from qgis.core import QgsLegendStyle, QgsLayerTreeLayer, QgsLegendRenderer
for _n in leg.model().rootGroup().findLayers():
    QgsLegendRenderer.setNodeLegendStyle(_n, QgsLegendStyle.Hidden)
for _st, _sz, _b in [(QgsLegendStyle.Title, 12, True), (QgsLegendStyle.SymbolLabel, 9, False)]:
    _tf = QgsTextFormat(); _fo = QFont("Arial"); _fo.setBold(_b); _tf.setFont(_fo); _tf.setSize(_sz)
    leg.rstyle(_st).setTextFormat(_tf)
lay.addLayoutItem(leg); leg.attemptMove(QgsLayoutPoint(205, 25, mm))

sb = QgsLayoutItemScaleBar(lay); sb.setStyle("Single Box"); sb.setLinkedMap(mp)
sb.setUnits(QgsUnitTypes.DistanceKilometers); sb.setUnitLabel("км"); sb.setNumberOfSegments(4)
sb.setNumberOfSegmentsLeft(0); sb.setUnitsPerSegment(200); sb.setNumberOfSegments(3)
_tf = QgsTextFormat(); _tf.setFont(QFont("Arial")); _tf.setSize(8); sb.setTextFormat(_tf)
lay.addLayoutItem(sb); sb.attemptMove(QgsLayoutPoint(12, 168, mm))

na = QgsLayoutItemPicture(lay); na.setPicturePath(":/images/north_arrows/layout_default_north_arrow.svg")
lay.addLayoutItem(na); na.attemptMove(QgsLayoutPoint(184, 27, mm)); na.attemptResize(QgsLayoutSize(10, 14, mm))
na.setLinkedMap(mp)

tbl = QgsLayoutItemAttributeTable.create(lay); tbl.setVectorLayer(lyr)
cols = []
for fld, head, wdt in [("oblys", "Облыс / қала", 47), ("jagdai_sany", "Жағдай", 14), ("ulesi_pct", "Үлесі, %", 15)]:
    c = QgsLayoutTableColumn(); c.setAttribute('format_number("ulesi_pct", 1)' if fld == "ulesi_pct" else fld); c.setHeading(head); c.setWidth(wdt); cols.append(c)
tbl.setColumns(cols)
sc = QgsLayoutTableColumn(); sc.setAttribute("ulesi_pct"); sc.setSortOrder(Qt.DescendingOrder)
tbl.setSortColumns([sc])
tbl.setMaximumNumberOfFeatures(20)
hf = QgsTextFormat(); hfo = QFont("Arial"); hfo.setBold(True); hf.setFont(hfo); hf.setSize(7)
cf = QgsTextFormat(); cf.setFont(QFont("Arial")); cf.setSize(7)
tbl.setHeaderTextFormat(hf); tbl.setContentTextFormat(cf); tbl.setCellMargin(0.8)
fr = QgsLayoutFrame(lay, tbl); fr.attemptResize(QgsLayoutSize(82, 100, mm)); fr.attemptMove(QgsLayoutPoint(205, 78, mm))
tbl.addFrame(fr)

label("Барлығы: 6 816 жағдай. Деректер — үлгі (шамамен алынған), нақты статистикамен ауыстырыңыз: "
      "stat.gov.kz, ҚР ДСМ. Шекаралар: Natural Earth.", 8, 188, 280, 10, 7.5)

lay.refresh()
proj.layoutManager().addLayout(lay)
proj.write(f"{OUT}/tuberkulez_kartasy.qgz")

ex = QgsLayoutExporter(lay)
s = QgsLayoutExporter.ImageExportSettings(); s.dpi = 150
print("png", ex.exportToImage(f"{OUT}/tuberkulez_kartasy.png", s))
print("pdf", ex.exportToPdf(f"{OUT}/tuberkulez_kartasy.pdf", QgsLayoutExporter.PdfExportSettings()))
app.exitQgis()
