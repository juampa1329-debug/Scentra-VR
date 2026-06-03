import { writeProjectJson } from "../storage/safePaths.js";
export async function writePipelineLog(path, entry) {
    await writeProjectJson(path, entry);
}
