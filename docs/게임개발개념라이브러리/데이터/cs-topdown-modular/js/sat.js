class SAT {
  static getPolygonVertices(x, y, w, h, angle) {
    const cos = Math.cos(angle), sin = Math.sin(angle);
    const hw = w / 2, hh = h / 2;
    const corners = [
      { x: -hw, y: -hh }, { x: hw, y: -hh },
      { x: hw, y: hh },   { x: -hw, y: hh }
    ];
    return corners.map(c => ({
      x: x + (c.x * cos - c.y * sin),
      y: y + (c.x * sin + c.y * cos)
    }));
  }
  static getAxes(vertices) {
    const axes = [];
    for (let i = 0; i < vertices.length; i++) {
      const p1 = vertices[i], p2 = vertices[(i + 1) % vertices.length];
      const edge = { x: p2.x - p1.x, y: p2.y - p1.y };
      const normal = { x: -edge.y, y: edge.x };
      const len = Math.hypot(normal.x, normal.y);
      axes.push({ x: normal.x / len, y: normal.y / len });
    }
    return axes;
  }
  static project(vertices, axis) {
    let min = Infinity, max = -Infinity;
    for (let v of vertices) {
      const proj = v.x * axis.x + v.y * axis.y;
      if (proj < min) min = proj;
      if (proj > max) max = proj;
    }
    return { min, max };
  }
  static checkCirclePoly(circle, verts) {
    let overlap = Infinity, smallestAxis = null;
    const axes = this.getAxes(verts);
    let closestVert = verts[0], minDist = Infinity;
    for (let v of verts) {
      const d = Math.hypot(v.x - circle.x, v.y - circle.y);
      if (d < minDist) { minDist = d; closestVert = v; }
    }
    const extraAxis = { x: circle.x - closestVert.x, y: circle.y - closestVert.y };
    const len = Math.hypot(extraAxis.x, extraAxis.y);
    if (len > 0) axes.push({ x: extraAxis.x / len, y: extraAxis.y / len });

    for (let axis of axes) {
      const pPoly = this.project(verts, axis);
      const centerProj = circle.x * axis.x + circle.y * axis.y;
      const pCircle = { min: centerProj - circle.r, max: centerProj + circle.r };
      if (pPoly.max < pCircle.min || pCircle.max < pPoly.min) return null;
      const o = Math.min(pPoly.max - pCircle.min, pCircle.max - pPoly.min);
      if (o < overlap) { overlap = o; smallestAxis = axis; }
    }

    let polyCenter = { x: 0, y: 0 };
    verts.forEach(v => { polyCenter.x += v.x; polyCenter.y += v.y; });
    polyCenter.x /= verts.length; polyCenter.y /= verts.length;
    const dir = { x: circle.x - polyCenter.x, y: circle.y - polyCenter.y };
    if (dir.x * smallestAxis.x + dir.y * smallestAxis.y < 0) {
      smallestAxis = { x: -smallestAxis.x, y: -smallestAxis.y };
    }
    return { axis: smallestAxis, overlap };
  }
}
